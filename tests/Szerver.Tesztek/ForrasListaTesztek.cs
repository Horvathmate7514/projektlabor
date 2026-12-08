using LeltarKezelo.Kozos.Import;
using LeltarKezelo.Kozos.Leltar;
using LeltarKezelo.Szerver.Adat;
using LeltarKezelo.Szerver.Adat.Entitasok;
using LeltarKezelo.Szerver.Szolgaltatasok.Import;
using Microsoft.EntityFrameworkCore;
using Xunit.Abstractions;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>
/// Az oktatótól kapott két SAP-eszközlista importja (<c>db/minta/261 lista…</c>, <c>262 lista…</c>, D-053):
/// fejlécfelismerés kézi hozzárendelés nélkül, összegsorok, alszámok, kódok és ismételt import.
/// </summary>
public class ForrasListaTesztek(ITestOutputHelper kimenet)
{
    private const string Lista261 = "261 lista_20260909 (1).XLSX";
    private const string Lista262 = "262 lista_20260909.XLSX";
    private static readonly DateTime Most = new(2026, 12, 8, 10, 0, 0, DateTimeKind.Utc);

    private readonly string _adatbazis = Guid.NewGuid().ToString();

    private LeltarDbContext Kontextus() =>
        new(new DbContextOptionsBuilder<LeltarDbContext>().UseInMemoryDatabase(_adatbazis).Options);

    private void Feltoltes(params string[] telephelyek)
    {
        using var db = Kontextus();
        db.KodTipusok.AddRange(
            new KodTipus { Id = 1, Nev = "SAP szám" }, new KodTipus { Id = 2, Nev = "Leltári szám 1" },
            new KodTipus { Id = 3, Nev = "Leltári szám 2" }, new KodTipus { Id = 4, Nev = "Gyártási szám" });
        db.EszkozAllapotok.Add(new EszkozAllapot { Id = 1, Nev = "aktív", Sorrend = 1 });
        for (var i = 0; i < telephelyek.Length; i++)
            db.Leltarkorzetek.Add(new Leltarkorzet { Id = i + 1, Kod = telephelyek[i], Nev = $"{telephelyek[i][..3]} lista" });
        db.Felhasznalok.Add(new Felhasznalo { Id = 1, Felhasznalonev = "admin", Nev = "Admin", JelszoHash = "-" });
        db.SaveChanges();
    }

    private static FileStream Fajl(string nev) => File.OpenRead(SqlServerAdatbazis.RepoUt(Path.Combine("db", "minta", nev)));

    private async Task<ImportElemzes> ElemzesAsync(string nev)
    {
        await using var db = Kontextus();
        await using var fajl = Fajl(nev);
        return await new ImportSzolgaltatas(db, new ImportTesztek.RogzitettIdo(Most)).ElemzesAsync(fajl, nev, null, default);
    }

    private async Task<ImportEredmeny> ImportAsync(string nev)
    {
        await using var db = Kontextus();
        await using var fajl = Fajl(nev);
        return await new ImportSzolgaltatas(db, new ImportTesztek.RogzitettIdo(Most)).VegrehajtasAsync(fajl, nev, 1, null, default);
    }

    private void Kiir(ImportElemzes e)
    {
        kimenet.WriteLine($"{e.Fajlnev}: {e.Osszesites} összegsor: {e.KihagyottOsszegsorok}");
        foreach (var g in e.Sorok.SelectMany(s => s.Uzenetek).GroupBy(u => (u.Sulyossag, u.Mezo)).OrderByDescending(g => g.Count()))
            kimenet.WriteLine($"  {g.Count(),5} {g.Key.Sulyossag} {g.Key.Mezo}: {g.First().Szoveg}");
    }

    [Fact]
    public async Task A_261_lista_kezi_hozzarendeles_nelkul_beolvashato()
    {
        Feltoltes("2610000000");

        var e = await ElemzesAsync(Lista261);
        Kiir(e);

        Assert.Equal(1, e.FejlecSor);
        Assert.Equal(
            [ImportMezo.SapSzam, ImportMezo.Alszam, ImportMezo.LeltariSzam1, ImportMezo.LeltariSzam2, ImportMezo.BeszerzesDatuma,
             ImportMezo.Megnevezes, ImportMezo.Ertek, ImportMezo.Leltarkorzet, ImportMezo.GyartasiSzam, ImportMezo.Mennyiseg],
            e.Oszlopok.Select(o => o.Mezo));
        Assert.Equal((1089, 1089, 0), (e.Osszesites.Sorok, e.Osszesites.Uj, e.Osszesites.Hibas));
        Assert.Equal(1064, e.KihagyottOsszegsorok);
        Assert.Contains("Pénznem", e.IsmeretlenOszlopok);
    }

    [Fact]
    public async Task Az_alszamos_sor_kulon_eszkoz_es_a_foeszkoz_kiegeszitoje()
    {
        Feltoltes("2610000000");

        var eredmeny = await ImportAsync(Lista261);

        Assert.Equal(ImportStatusz.Sikeres, eredmeny.Statusz);
        await using var db = Kontextus();
        var fo = await db.EszkozKodok.Where(k => k.Ertek == "3021649" && k.KodTipusId == 1).Select(k => k.EszkozId).SingleAsync();
        var al = await db.EszkozKodok.Where(k => k.Ertek == "3021649-0001" && k.KodTipusId == 1).Select(k => k.EszkozId).SingleAsync();
        var alKodok = await db.EszkozKodok.Where(k => k.EszkozId == al).Select(k => k.KodTipusId).ToListAsync();
        Assert.True(await db.Kiegeszitok.AnyAsync(k => k.FoEszkozId == fo && k.KiegeszitoEszkozId == al && k.ErvenyesIg == null));
        Assert.DoesNotContain(2L, alKodok);
        Assert.Equal(26, await db.Kiegeszitok.CountAsync());

        var szek = await db.Eszkozok.Include(e => e.Kodok).SingleAsync(e => e.Kodok.Any(k => k.Ertek == "3009913"));
        Assert.Equal(("TÁRGYALÓSZÉK", "280497", 1), (szek.Megnevezes, szek.Kodok.Single(k => k.KodTipusId == 2).Ertek, szek.ElvartMennyiseg));
        Assert.Equal("1224-280497", szek.Kodok.Single(k => k.KodTipusId == 3).Ertek);
    }

    [Fact]
    public async Task A_ket_lista_egymas_utan_es_ismetelten_importalhato()
    {
        Feltoltes("2610000000", "2620000000");

        var elso = await ImportAsync(Lista261);
        var e262 = await ElemzesAsync(Lista262);
        Kiir(e262);
        var masodik = await ImportAsync(Lista262);
        var ujra = await ElemzesAsync(Lista261);
        Kiir(ujra);

        Assert.Equal(1089, elso.Uj);
        Assert.Equal(1794, e262.KihagyottOsszegsorok);
        Assert.Equal(2531, e262.Osszesites.Sorok);
        // A két lista 5 leltárszáma (pl. 017602) két különböző SAP-eszközön szerepel: valódi adathiba, a sor kimarad.
        Assert.Equal((2526, 5), (e262.Osszesites.Uj, e262.Osszesites.Hibas));
        Assert.All(e262.Sorok.Where(s => s.Allapot == ImportSorAllapot.Hibas),
            s => Assert.Contains(s.Uzenetek, u => u.Mezo == ImportMezo.LeltariSzam1 && u.Sulyossag == UzenetSulyossag.Hiba));
        Assert.Equal((ImportStatusz.Reszleges, 2526), (masodik.Statusz, masodik.Uj));
        Assert.Equal((0, 1089, 0), (ujra.Osszesites.Uj, ujra.Osszesites.Valtozatlan, ujra.Osszesites.Hibas));
    }
}
