using System.Net;
using System.Net.Http.Json;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Kozos.Naplo;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>Eszköz felvitele, módosítása és az összetett szűrés (11. alkalom, kiírás 9. és 13. pont).</summary>
public class EszkozAdminTesztek(LeltarGyar gyar) : IClassFixture<LeltarGyar>
{
    private const long Sap = 1;
    private const long Leltari = 2;

    private static EszkozAdatok Adatok(string nev, params EszkozKodBevitel[] kodok) =>
        new(nev, LeltarGyar.MikKorzet, LeltarGyar.MonitorTipus, 1, "db", 120000m, new DateOnly(2026, 3, 1), null, kodok);

    private static async Task<List<EszkozListaElem>> ListaAsync(HttpClient kliens, string szuro) =>
        (await kliens.GetFromJsonAsync<LapozottLista<EszkozListaElem>>($"{ApiUtvonalak.Eszkozok}?oldalMeret=200&{szuro}"))!.Elemek.ToList();

    [Fact]
    public async Task Uj_eszkoz_felveheto_es_a_kodjaival_azonnal_kereshető()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        var valasz = await felelos.PostAsJsonAsync(ApiUtvonalak.Eszkozok,
            Adatok("  Új projektor ", new(Sap, " sap-9001 "), new(Leltari, "L-9001")));
        var uj = await valasz.Content.ReadFromJsonAsync<EszkozReszletek>();
        var talalat = await ListaAsync(felelos, "kereses=SAP-9001");

        Assert.Equal(HttpStatusCode.Created, valasz.StatusCode);
        Assert.Equal(("Új projektor", "aktív", "Monitor"), (uj!.Megnevezes, uj.Allapot, uj.EszkozTipus));
        Assert.Equal(["sap-9001", "L-9001"], uj.Kodok.Select(k => k.Ertek));
        Assert.Equal(uj.Id, Assert.Single(talalat).Id);
        Assert.Equal(valasz.Headers.Location!.AbsolutePath.TrimStart('/'), ApiUtvonalak.Eszkoz(uj.Id));
    }

    [Theory]
    [InlineData("", 1, "SAP-9100", HttpStatusCode.BadRequest)]
    [InlineData("Szék", 0, "SAP-9101", HttpStatusCode.BadRequest)]
    [InlineData("Szék", 1, " ", HttpStatusCode.BadRequest)]
    [InlineData("Szék", 1, "sap-0002", HttpStatusCode.Conflict)]
    public async Task Hibas_adat_vagy_foglalt_kod_elutasitva(string nev, int mennyiseg, string kod, HttpStatusCode vart)
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        var valasz = await felelos.PostAsJsonAsync(ApiUtvonalak.Eszkozok,
            Adatok(nev, new EszkozKodBevitel(Sap, kod)) with { ElvartMennyiseg = mennyiseg });

        Assert.Equal(vart, valasz.StatusCode);
    }

    [Fact]
    public async Task Leltarozo_nem_vehet_fel_eszkozt()
    {
        var leltarozo = await gyar.BejelentkezettKliensAsync(LeltarGyar.Leltarozo);

        var valasz = await leltarozo.PostAsJsonAsync(ApiUtvonalak.Eszkozok, Adatok("Tiltott", new EszkozKodBevitel(Sap, "SAP-9200")));

        Assert.Equal(HttpStatusCode.Forbidden, valasz.StatusCode);
    }

    [Fact]
    public async Task Modositaskor_a_kimaradt_kod_inaktiv_lesz_es_a_valtozas_naplozodik()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);
        var uj = await (await felelos.PostAsJsonAsync(ApiUtvonalak.Eszkozok,
            Adatok("Lézernyomtató", new(Sap, "SAP-9300"), new(Leltari, "L-9300")))).Content.ReadFromJsonAsync<EszkozReszletek>();

        var valasz = await felelos.PutAsJsonAsync(ApiUtvonalak.Eszkoz(uj!.Id),
            Adatok("Lézernyomtató (2. emelet)", new(Sap, "SAP-9300"), new(Leltari, "L-9301")) with { ElvartMennyiseg = 2 });
        var modositott = await valasz.Content.ReadFromJsonAsync<EszkozReszletek>();
        var regiKoddal = await ListaAsync(felelos, "kereses=L-9300");
        var naplo = (await felelos.GetFromJsonAsync<LapozottLista<NaploElem>>(
            $"{ApiUtvonalak.AuditNaplo}?entitas=Eszkoz&entitasId={uj.Id}&oldalMeret=50"))!.Elemek;

        Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        Assert.Equal(("Lézernyomtató (2. emelet)", 2), (modositott!.Megnevezes, modositott.ElvartMennyiseg));
        Assert.Equal(
            [("SAP-9300", true), ("L-9300", false), ("L-9301", true)],
            modositott.Kodok.Select(k => (k.Ertek, k.Aktiv)).OrderBy(k => k.Ertek != "SAP-9300").ThenBy(k => k.Ertek));
        Assert.Empty(regiKoddal);
        Assert.Contains(naplo, n => n.Muvelet == NaploMuveletek.Modositas);
    }

    [Fact]
    public async Task Nem_letezo_eszkoz_modositasa_404()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        var valasz = await felelos.PutAsJsonAsync(ApiUtvonalak.Eszkoz(99999), Adatok("Nincs", new EszkozKodBevitel(Sap, "SAP-9400")));

        Assert.Equal(HttpStatusCode.NotFound, valasz.StatusCode);
    }

    [Fact]
    public async Task Osszetett_szures_es_rendezes()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        var megszuntek = await ListaAsync(felelos, "megszunt=true");
        var elok = await ListaAsync(felelos, $"megszunt=false&leltarkorzetId={LeltarGyar.MikKorzet}&rendezes=megnevezes&csokkeno=true");
        var rossz = await felelos.GetAsync($"{ApiUtvonalak.Eszkozok}?rendezes=jelszo");

        Assert.Equal("Régi nyomtató", Assert.Single(megszuntek).Megnevezes);
        Assert.DoesNotContain(elok, e => e.Megnevezes == "Régi nyomtató");
        Assert.Equal(elok.Select(e => e.Megnevezes).OrderDescending(StringComparer.CurrentCulture), elok.Select(e => e.Megnevezes));
        Assert.Equal(HttpStatusCode.BadRequest, rossz.StatusCode);
    }

    [Fact]
    public async Task Hibas_token_401_ervenytelen_verzio_400_tul_nagy_oldal_korlatozva()
    {
        var hamis = gyar.CreateClient();
        hamis.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "nem.ervenyes.token");
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        var tokennel = await hamis.GetAsync(ApiUtvonalak.Eszkozok);
        var verzioval = await felelos.PutAsJsonAsync(ApiUtvonalak.Eszkoz(1),
            Adatok("Asztali számítógép", new EszkozKodBevitel(Sap, "SAP-0001")) with { Verzio = "!!nem-base64!!" });
        var lap = await felelos.GetFromJsonAsync<LapozottLista<EszkozListaElem>>($"{ApiUtvonalak.Eszkozok}?oldalMeret=100000&oldal=-5");

        Assert.Equal(HttpStatusCode.Unauthorized, tokennel.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, verzioval.StatusCode);
        Assert.Equal((1, EszkozSzuro.MaxOldalMeret), (lap!.Oldal, lap.OldalMeret));
    }
}
