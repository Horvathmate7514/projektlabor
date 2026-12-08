using System.Net;
using ClosedXML.Excel;
using LeltarKezelo.Kozos;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>Eszközriport Excelben helyiség, felelős, típus, állapot és körzet szerint (11. alkalom, D-054).</summary>
public class EszkozRiportTesztek(EszkozRiportTesztek.Gyar gyar) : IClassFixture<EszkozRiportTesztek.Gyar>
{
    public sealed class Gyar : LeltarGyar;

    private static async Task<XLWorkbook> RiportAsync(HttpClient kliens, string lekerdezes)
    {
        var valasz = await kliens.GetAsync($"{ApiUtvonalak.EszkozRiport}?{lekerdezes}");
        Assert.Equal(HttpStatusCode.OK, valasz.StatusCode);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", valasz.Content.Headers.ContentType?.MediaType);
        return new XLWorkbook(new MemoryStream(await valasz.Content.ReadAsByteArrayAsync()));
    }

    private static List<string[]> Sorok(IXLWorksheet lap, int oszlopok) =>
        lap.RowsUsed().Where(r => r.RowNumber() >= 5)
            .Select(r => Enumerable.Range(1, oszlopok).Select(c => r.Cell(c).GetFormattedString()).ToArray())
            .ToList();

    [Fact]
    public async Task Helyiseg_szerinti_riport_osszesitovel_es_csoportositott_listaval()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        using var fuzet = await RiportAsync(felelos, "csoport=Helyiseg");
        var osszesites = Sorok(fuzet.Worksheet("Összesítés"), 3);
        var eszkozok = Sorok(fuzet.Worksheet("Eszközök"), 3);

        Assert.Equal("Eszközriport – Helyiség szerint", fuzet.Worksheet("Összesítés").Cell(1, 1).GetString());
        Assert.Equal(["I 101", "1", "1"], osszesites[0]);
        Assert.Equal(["I 102", "1", "1"], osszesites[1]);
        Assert.Equal(["(nincs megadva)", "3", "5"], osszesites[2]);
        Assert.Equal("Összesen", osszesites[^1][0]);
        Assert.Equal(["I 101", "1", "Asztali számítógép"], eszkozok[0]);
        Assert.Equal(5, eszkozok.Count);
        Assert.Equal("(nincs megadva)", eszkozok[^1][0]);
    }

    [Theory]
    [InlineData("Felelos", "Kovács Anna")]
    [InlineData("Tipus", "Monitor")]
    [InlineData("Allapot", "aktív")]
    [InlineData("Korzet", "GTK-01")]
    public async Task Minden_csoportositas_elkeszul(string csoport, string vartCsoport)
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);

        using var fuzet = await RiportAsync(felelos, $"csoport={csoport}");

        Assert.Contains(Sorok(fuzet.Worksheet("Összesítés"), 1), s => s[0] == vartCsoport);
    }

    [Fact]
    public async Task A_lista_szuroi_es_a_lathatosag_ervenyesek()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);
        var megtekinto = await gyar.BejelentkezettKliensAsync(LeltarGyar.Megtekinto);

        using var elok = await RiportAsync(felelos, "csoport=Allapot&megszunt=false");
        using var sajatEgyseg = await RiportAsync(megtekinto, "csoport=Korzet");
        var rossz = await felelos.GetAsync($"{ApiUtvonalak.EszkozRiport}?csoport=Nincs");
        var nevtelen = await gyar.CreateClient().GetAsync(ApiUtvonalak.EszkozRiport);

        Assert.DoesNotContain(Sorok(elok.Worksheet("Eszközök"), 8), s => s[7] == "selejtezett");
        Assert.Contains("csak élő", elok.Worksheet("Eszközök").Cell(2, 1).GetString());
        Assert.All(Sorok(sajatEgyseg.Worksheet("Eszközök"), 7), s => Assert.Equal("GTK-01", s[6]));
        Assert.Equal(HttpStatusCode.BadRequest, rossz.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, nevtelen.StatusCode);
    }
}
