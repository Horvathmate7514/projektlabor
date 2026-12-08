using ClosedXML.Excel;
using LeltarKezelo.Kozos.Eszkozok;

namespace LeltarKezelo.Szerver.Szolgaltatasok;

/// <summary>
/// Eszközriport helyiség, felelős, típus, állapot vagy körzet szerint (11. alkalom, kiírás 14. pont, D-054):
/// csoportonkénti összesítő és a csoportosított eszközlista egy munkafüzetben, a 9. alkalmi export formájában.
/// </summary>
public static class EszkozRiportExcel
{
    private static readonly XLColor FejlecSzin = XLColor.FromHtml("#D9E2E3");
    private static readonly XLColor CsoportSzin = XLColor.FromHtml("#EEF4F5");

    public static byte[] Keszites(EszkozRiportCsoport csoport, IReadOnlyList<EszkozRiportSor> sorok, string szuroLeiras, DateTime keszult)
    {
        var csoportNev = EszkozRiportSor.CsoportNev(csoport);
        using var munkafuzet = new XLWorkbook();

        var osszesito = munkafuzet.AddWorksheet("Összesítés");
        Cim(osszesito, $"Eszközriport – {csoportNev} szerint", szuroLeiras, keszult, sorok.Count);
        string[] osszFejlec = [csoportNev, "Tételek", "Darab", "Érték összesen (Ft)"];
        var r = Fejlec(osszesito, osszFejlec);
        foreach (var g in sorok.GroupBy(s => s.Csoport))
        {
            osszesito.Cell(r, 1).Value = g.Key;
            osszesito.Cell(r, 2).Value = g.Count();
            osszesito.Cell(r, 3).Value = g.Sum(s => s.Mennyiseg);
            osszesito.Cell(r, 4).Value = g.Sum(s => s.Ertek ?? 0);
            r++;
        }
        if (sorok.Count > 0)
        {
            osszesito.Cell(r, 1).Value = "Összesen";
            for (var c = 2; c <= 4; c++)
                osszesito.Cell(r, c).FormulaA1 = $"SUM({osszesito.Cell(5, c).Address}:{osszesito.Cell(r - 1, c).Address})";
            osszesito.Row(r).Style.Font.SetBold();
            osszesito.Range(5, 4, r, 4).Style.NumberFormat.Format = "#,##0";
        }
        else
            osszesito.Cell(r, 1).Value = "A szűrésnek egy eszköz sem felel meg.";
        Lezaras(osszesito, osszFejlec.Length, r);

        var lap = munkafuzet.AddWorksheet("Eszközök");
        Cim(lap, $"Eszközök – {csoportNev} szerint", szuroLeiras, keszult, sorok.Count);
        string[] fejlec = [csoportNev, "Azonosító", "Megnevezés", "SAP szám", "Leltári szám", "Típus", "Körzet", "Állapot",
            "Helyiség", "Felelős", "Mennyiség", "Egység", "Érték (Ft)", "Beszerzés"];
        r = Fejlec(lap, fejlec);
        string? elozo = null;
        foreach (var s in sorok)
        {
            object?[] ertekek = [s.Csoport, s.EszkozId, s.Megnevezes, s.SapSzam, s.LeltariSzam, s.EszkozTipus, s.LeltarkorzetKod,
                s.Allapot, s.Helyiseg, s.Felelos, s.Mennyiseg, s.MennyisegiEgyseg, s.Ertek,
                s.BeszerzesDatuma?.ToDateTime(TimeOnly.MinValue)];
            for (var c = 0; c < ertekek.Length; c++)
                lap.Cell(r, c + 1).Value = XLCellValue.FromObject(ertekek[c]);
            // A csoport első sora kiemelt, hogy nyomtatva is látszódjon a határ.
            if (s.Csoport != elozo)
                lap.Range(r, 1, r, fejlec.Length).Style.Fill.SetBackgroundColor(CsoportSzin).Border.SetTopBorder(XLBorderStyleValues.Thin);
            elozo = s.Csoport;
            r++;
        }
        if (sorok.Count == 0)
            lap.Cell(r++, 1).Value = "A szűrésnek egy eszköz sem felel meg.";
        else
        {
            lap.Range(4, 1, r - 1, fejlec.Length).SetAutoFilter();
            lap.Range(5, 13, r - 1, 13).Style.NumberFormat.Format = "#,##0";
            lap.Range(5, 14, r - 1, 14).Style.DateFormat.Format = "yyyy.mm.dd.";
            // Szöveges kódok: a vezető nullák (pl. 024540) Excelben is megmaradnak.
            lap.Range(5, 4, r - 1, 5).Style.NumberFormat.Format = "@";
        }
        Lezaras(lap, fejlec.Length, r);
        lap.PageSetup.PageOrientation = XLPageOrientation.Landscape;
        lap.PageSetup.FitToPages(1, 0);
        lap.PageSetup.SetRowsToRepeatAtTop(4, 4);

        using var kimenet = new MemoryStream();
        munkafuzet.SaveAs(kimenet);
        return kimenet.ToArray();
    }

    private static void Cim(IXLWorksheet lap, string cim, string szuroLeiras, DateTime keszult, int darab)
    {
        lap.Cell(1, 1).Value = cim;
        lap.Cell(1, 1).Style.Font.SetBold().Font.SetFontSize(14);
        lap.Cell(2, 1).Value = $"Szűrés: {szuroLeiras} · {darab} eszköz · készült: {keszult:yyyy.MM.dd. HH:mm} (UTC)";
    }

    private static int Fejlec(IXLWorksheet lap, string[] fejlec)
    {
        for (var c = 0; c < fejlec.Length; c++)
            lap.Cell(4, c + 1).Value = fejlec[c];
        lap.Range(4, 1, 4, fejlec.Length).Style.Font.SetBold().Fill.SetBackgroundColor(FejlecSzin);
        return 5;
    }

    private static void Lezaras(IXLWorksheet lap, int oszlopok, int utolsoSor)
    {
        lap.SheetView.FreezeRows(4);
        lap.Columns(1, oszlopok).AdjustToContents(4, Math.Max(4, utolsoSor));
    }
}
