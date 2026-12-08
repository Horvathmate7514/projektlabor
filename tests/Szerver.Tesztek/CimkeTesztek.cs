using System.Net;
using System.Net.Http.Json;
using System.Text;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Cimkek;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Kozos.Naplo;
using LeltarKezelo.Kozos.Torzsadatok;
using LeltarKezelo.Szerver.Adat;
using LeltarKezelo.Szerver.Adat.Entitasok;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>Eszköz- és helyiségcímkék PDF-ben (kiegészítő funkció B, 12. alkalom, D-055).</summary>
public class CimkeTesztek(CimkeTesztek.Gyar gyar) : IClassFixture<CimkeTesztek.Gyar>
{
    public sealed class Gyar : LeltarGyar
    {
        protected override void Feltoltes(LeltarDbContext db)
        {
            base.Feltoltes(db);
            var nemAscii = Kod(db.KodTipusok.Local.Single(k => k.Id == 2), "LŐ-0042");
            db.Eszkozok.Add(Eszkoz(KodNelkuli, "Ékezetes kódú eszköz", db.Leltarkorzetek.Find(MikKorzet)!, db.EszkozAllapotok.Find(1L)!, nemAscii));
        }
    }

    private const long KodNelkuli = 900;
    private const long Szamitogep = 1;
    private const long Monitor = 2;

    private Task<HttpClient> FelelosAsync() => gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

    private static async Task<byte[]> PdfAsync(HttpResponseMessage valasz)
    {
        Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        Assert.Equal("application/pdf", valasz.Content.Headers.ContentType?.MediaType);
        var tartalom = await valasz.Content.ReadAsByteArrayAsync();
        Assert.Equal("%PDF", Encoding.ASCII.GetString(tartalom, 0, 4));
        return tartalom;
    }

    private static int Oldalak(byte[] pdf) =>
        System.Text.RegularExpressions.Regex.Matches(Encoding.Latin1.GetString(pdf), @"/Type\s*/Page[^s]").Count;

    private static async Task<List<NaploElem>> NaploAsync(HttpClient kliens, string entitas, long id) =>
        (await kliens.GetFromJsonAsync<LapozottLista<NaploElem>>($"{ApiUtvonalak.AuditNaplo}?entitas={entitas}&entitasId={id}"))!
            .Elemek.Where(n => n.Muvelet == NaploMuveletek.Cimkenyomtatas).ToList();

    [Fact]
    public async Task Eszkozcimke_a_leltari_szammal_keszul_es_naplozodik()
    {
        var felelos = await FelelosAsync();
        var elotte = (await NaploAsync(felelos, nameof(Eszkoz), Monitor)).Count;

        var pdf = await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres([Szamitogep, Monitor])));
        var naplo = await NaploAsync(felelos, nameof(Eszkoz), Szamitogep);

        Assert.Equal(1, Oldalak(pdf));
        Assert.Contains("\"Kod\":\"L-1001\"", naplo[0].UjErtekJson);
        Assert.Contains("CK-", naplo[0].UjErtekJson);
        Assert.Equal(elotte + 1, (await NaploAsync(felelos, nameof(Eszkoz), Monitor)).Count);
    }

    [Fact]
    public async Task Nyomtathato_kod_nelkul_uj_belso_vonalkod_keszul_QR_kodhoz_a_meglevo_eleg()
    {
        var felelos = await FelelosAsync();

        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres([KodNelkuli], Formatum: CimkeKodFormatum.QrKod)));
        var qrUtan = await felelos.GetFromJsonAsync<EszkozReszletek>(ApiUtvonalak.Eszkoz(KodNelkuli));
        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres([KodNelkuli])));
        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres([KodNelkuli])));
        var vonalkodUtan = await felelos.GetFromJsonAsync<EszkozReszletek>(ApiUtvonalak.Eszkoz(KodNelkuli));

        Assert.DoesNotContain(qrUtan!.Kodok, k => k.KodTipus == "Belső vonalkód");
        var belso = Assert.Single(vonalkodUtan!.Kodok, k => k.KodTipus == "Belső vonalkód");
        Assert.Equal(("BV-00000900", true), (belso.Ertek, belso.Aktiv));
    }

    [Fact]
    public async Task Helyiseg_osszes_eszkoze_es_a_helyisegcimke_vonalkoddal()
    {
        var felelos = await FelelosAsync();

        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres(HelyisegId: LeltarGyar.Terem101)));
        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.HelyisegCimkek, new HelyisegCimkeKeres([LeltarGyar.Terem101, 2])));
        var helyisegek = await felelos.GetFromJsonAsync<List<HelyisegAdat>>(ApiUtvonalak.Helyisegek);
        await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.HelyisegCimkek, new HelyisegCimkeKeres([LeltarGyar.Terem101])));
        var ujra = await felelos.GetFromJsonAsync<List<HelyisegAdat>>(ApiUtvonalak.Helyisegek);

        Assert.Equal("H-000001", helyisegek!.Single(h => h.Id == LeltarGyar.Terem101).Vonalkod);
        Assert.Equal("H-000002", helyisegek!.Single(h => h.Id == 2).Vonalkod);
        Assert.Equal("H-000001", ujra!.Single(h => h.Id == LeltarGyar.Terem101).Vonalkod);
        Assert.Equal(2, (await NaploAsync(felelos, nameof(Helyiseg), LeltarGyar.Terem101)).Count);
    }

    [Fact]
    public async Task Tobb_lapos_iv_reszben_hasznalt_ivvel()
    {
        var felelos = await FelelosAsync();
        var elrendezes = new CimkeElrendezes { Oszlopok = 2, Sorok = 2, MargoFelul = 10, MargoOldalt = 10, Koz = 3, KihagyottHelyek = 3 };

        var pdf = await PdfAsync(await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek,
            new EszkozCimkeKeres([1, 2, 3, 4], Elrendezes: elrendezes)));

        Assert.Equal(2, Oldalak(pdf));
    }

    [Fact]
    public async Task Hibas_keresek_es_jogosultsag()
    {
        var felelos = await FelelosAsync();
        var leltarozo = await gyar.BejelentkezettKliensAsync(LeltarGyar.Leltarozo);
        var ures = await (await felelos.PostAsJsonAsync(ApiUtvonalak.Helyisegek, new HelyisegMentes("Ü", "1")))
            .Content.ReadFromJsonAsync<HelyisegKezelesAdat>();

        var esetek = new (EszkozCimkeKeres Keres, HttpStatusCode Vart)[]
        {
            (new EszkozCimkeKeres(), HttpStatusCode.BadRequest),
            (new EszkozCimkeKeres([1, 9999]), HttpStatusCode.NotFound),
            (new EszkozCimkeKeres(HelyisegId: ures!.Id), HttpStatusCode.BadRequest),
            (new EszkozCimkeKeres([1], Elrendezes: new CimkeElrendezes { Oszlopok = 9 }), HttpStatusCode.BadRequest),
            (new EszkozCimkeKeres([1], Elrendezes: new CimkeElrendezes { Oszlopok = 6, MargoOldalt = 40 }), HttpStatusCode.BadRequest),
            (new EszkozCimkeKeres([1], Elrendezes: new CimkeElrendezes { KihagyottHelyek = 24 }), HttpStatusCode.BadRequest),
            (new EszkozCimkeKeres(Enumerable.Range(1, 1001).Select(i => (long)i).ToList()), HttpStatusCode.NotFound),
        };
        foreach (var (keres, vart) in esetek)
            Assert.Equal(vart, (await felelos.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, keres)).StatusCode);

        Assert.Equal(HttpStatusCode.Forbidden, (await leltarozo.PostAsJsonAsync(ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres([1]))).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await felelos.PostAsJsonAsync(ApiUtvonalak.HelyisegCimkek, new HelyisegCimkeKeres([]))).StatusCode);
    }
}
