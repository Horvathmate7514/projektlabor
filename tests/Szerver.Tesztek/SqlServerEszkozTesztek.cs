using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Szerver.Adat.Entitasok;
using LeltarKezelo.Szerver.Szolgaltatasok;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>Eszközmódosítás valódi SQL Serveren: optimista zárolás (D-052) és az aktív kód egyedi indexe (13. alkalom).</summary>
public class SqlServerEszkozTesztek(SqlServerAdatbazis adatbazis) : IClassFixture<SqlServerAdatbazis>
{
    private async Task<(long Id, EszkozAdatok Adatok)> EgyEszkozAsync()
    {
        await using var db = adatbazis.Kontextus();
        var e = await db.Eszkozok.Include(x => x.Kodok)
            .Where(x => !x.EszkozAllapot.Megszunt && x.Kodok.Any(k => k.Aktiv) && x.Leltarkorzet.Aktiv)
            .OrderBy(x => x.Id).FirstAsync();
        var reszletek = await new EszkozSzolgaltatas(db, new KorzetJogosultsag(db)).ReszletekAsync(e.Id, SqlServerTesztek.Admin, default);
        return (e.Id, new EszkozAdatok(e.Megnevezes, e.LeltarkorzetId, e.EszkozTipusId, e.ElvartMennyiseg, e.MennyisegiEgyseg,
            e.Ertek, e.BeszerzesDatuma, e.Megjegyzes,
            e.Kodok.Where(k => k.Aktiv).Select(k => new EszkozKodBevitel(k.KodTipusId, k.Ertek)).ToList(), reszletek!.Verzio));
    }

    private Task ModositasAsync(long id, EszkozAdatok adatok)
    {
        var db = adatbazis.Kontextus();
        return new EszkozKezelesSzolgaltatas(db, new KorzetJogosultsag(db), TimeProvider.System)
            .ModositasAsync(id, adatok, SqlServerTesztek.Admin, default);
    }

    [SqlServerFact]
    public async Task Elavult_verzioval_a_modositas_409_a_friss_verzioval_sikeres()
    {
        var (id, adatok) = await EgyEszkozAsync();
        Assert.NotNull(adatok.Verzio);

        await ModositasAsync(id, adatok with { Megjegyzes = "Első mentés" });
        var hiba = await Assert.ThrowsAsync<UzletiHiba>(() => ModositasAsync(id, adatok with { Megjegyzes = "Elavult mentés" }));
        var (_, friss) = await EgyEszkozAsync();
        await ModositasAsync(id, friss with { Megjegyzes = null });

        Assert.Equal(409, hiba.Statusz);
        Assert.NotEqual(adatok.Verzio, friss.Verzio);
    }

    [SqlServerFact]
    public async Task Az_aktiv_kod_egyedi_indexe_a_szolgaltatas_megkerulesekor_is_ved()
    {
        await using var db = adatbazis.Kontextus();
        await using var tranzakcio = await db.Database.BeginTransactionAsync();
        var foglalt = await db.EszkozKodok.Where(k => k.Aktiv).OrderBy(k => k.Id).FirstAsync();
        var masik = await db.Eszkozok.Where(e => e.Id != foglalt.EszkozId).Select(e => e.Id).FirstAsync();
        db.EszkozKodok.Add(new EszkozKod { EszkozId = masik, KodTipusId = foglalt.KodTipusId, Ertek = " " + foglalt.Ertek.ToLowerInvariant() });

        var hiba = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync());

        Assert.Contains(Assert.IsType<SqlException>(hiba.InnerException).Number, new[] { 2601, 2627 });
    }
}
