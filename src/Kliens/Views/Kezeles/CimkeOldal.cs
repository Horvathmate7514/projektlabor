using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Leltarkezelo.Client.Szolgaltatasok;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Cimkek;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Kozos.Torzsadatok;
using Microsoft.Win32;

namespace Leltarkezelo.Client.Views.Kezeles;

/// <summary>
/// Címkeív PDF-ben (kiegészítő funkció B, D-055): eszközcímke a kijelölt eszközökre vagy egy helyiség összes élő
/// eszközére, illetve helyiségcímke. Az elrendezés ellenőrzése és a kódok pótlása a szerver dolga.
/// </summary>
public sealed class CimkeOldal : ApiOldal
{
    private const string Eszkozok = "eszkoz", HelyisegEszkozei = "helyeszkoz", Helyisegek = "hely";
    private readonly ComboBox _fajta = Ui.Valaszto("Címke fajtája", [new(Eszkozok, "Kijelölt eszközök címkéje"),
        new(HelyisegEszkozei, "Egy helyiség összes eszközének címkéje"), new(Helyisegek, "Kijelölt helyiségek címkéje")]);
    private readonly ComboBox _formatum = Ui.Valaszto("Kód formátuma",
        [new(CimkeKodFormatum.Vonalkod, "Vonalkód (Code 128)"), new(CimkeKodFormatum.QrKod, "QR-kód")]);
    private readonly TextBox _kereses = Ui.Bevitel("Keresés az eszközök között");
    private readonly TextBox _oszlopok = Szam("Oszlopok száma", "3"), _sorok = Szam("Sorok száma", "8"),
        _margoFelul = Szam("Felső margó (mm)", "0"), _margoOldalt = Szam("Oldalsó margó (mm)", "0"),
        _koz = Szam("Címkék közötti köz (mm)", "0"), _kihagyott = Szam("Kihagyott helyek", "0");
    private readonly CheckBox _megnyit = new() { Content = "Megnyitás mentés után", IsChecked = true, Margin = new(4, 22, 10, 0) };
    private readonly Border _kartya = Ui.Kartya(new Grid());
    private DataGrid _tabla = Ui.Tabla();
    private string _betoltott = Eszkozok;

    public CimkeOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        Eszkoztar.Children.Add(Ui.Mezo("Címke fajtája", _fajta));
        Eszkoztar.Children.Add(Ui.Mezo("Keresés (csak eszközcímkénél)", _kereses));
        Eszkoztar.Children.Add(Muvelet("Lista frissítése", Frissites));
        Eszkoztar.Children.Add(Ui.Mezo("Kód", _formatum));
        Eszkoztar.Children.Add(Ui.Mezo("Oszlopok", _oszlopok)); Eszkoztar.Children.Add(Ui.Mezo("Sorok", _sorok));
        Eszkoztar.Children.Add(Ui.Mezo("Felső margó (mm)", _margoFelul)); Eszkoztar.Children.Add(Ui.Mezo("Oldalsó margó (mm)", _margoOldalt));
        Eszkoztar.Children.Add(Ui.Mezo("Köz (mm)", _koz)); Eszkoztar.Children.Add(Ui.Mezo("Kihagyott helyek", _kihagyott));
        Eszkoztar.Children.Add(_megnyit);
        Eszkoztar.Children.Add(Muvelet("Címkeív PDF készítése", Keszit));
        _fajta.SelectionChanged += async (_, _) => { if (IsLoaded) await Futtat(Frissites); };
        Kozep.Children.Add(_kartya);
    }

    private static TextBox Szam(string nev, string alap) { var mezo = Ui.Bevitel(nev, alap, 6); mezo.MinWidth = 70; return mezo; }

    protected override async Task Frissites()
    {
        if (!Munkamenet.Importalhat) throw new ArgumentException("Címkenyomtatáshoz Admin vagy Leltárfelelős szerepkör szükséges.");
        _betoltott = (string?)_fajta.SelectedValue ?? Eszkozok;
        if (_betoltott == Eszkozok)
        {
            var lista = await Api.EszkozokAsync(new EszkozSzuro { Kereses = _kereses.Text, Megszunt = false, OldalMeret = EszkozSzuro.MaxOldalMeret });
            _tabla = Ui.Tabla(("Megnevezés", "Megnevezes"), ("Kódok", "Kodok"), ("Helyiség", "Helyiseg"), ("Körzet", "LeltarkorzetKod"), ("Állapot", "Allapot"));
            _tabla.ItemsSource = lista.Elemek;
            Jelzes($"{lista.Osszesen} élő eszköz, ebből {lista.Elemek.Count} látszik (szűkíts kereséssel). Jelöld ki a címkézendőket (Ctrl/Shift + kattintás, Ctrl+A: mind).");
        }
        else
        {
            var helyek = (await Api.AdatokAsync<List<HelyisegKezelesAdat>>(ApiUtvonalak.HelyisegKezeles)).Where(h => h.Aktiv).ToList();
            _tabla = Ui.Tabla(("Épület", "Epulet"), ("Szobaszám", "Szobaszam"), ("Emelet", "Emelet"), ("Megnevezés", "Megnevezes"), ("Vonalkód", "Vonalkod"), ("Eszközök", "Eszkozok"));
            _tabla.ItemsSource = helyek;
            Jelzes(_betoltott == HelyisegEszkozei
                ? "Válassz egy helyiséget: az összes élő eszközére készül címke."
                : "Jelöld ki a helyiségeket. A hiányzó helyiség-vonalkód nyomtatáskor automatikusan pótlódik.");
        }
        // A közös stílus egyes kijelölést ad; itt több eszköz vagy helyiség is kijelölhető.
        if (_betoltott != HelyisegEszkozei) _tabla.SelectionMode = DataGridSelectionMode.Extended;
        _kartya.Child = _tabla;
    }

    private async Task Keszit()
    {
        if (_betoltott != (string?)_fajta.SelectedValue) await Frissites();
        var elrendezes = new CimkeElrendezes
        {
            Oszlopok = Egesz(_oszlopok, "Oszlopok", 1), Sorok = Egesz(_sorok, "Sorok", 1), KihagyottHelyek = Egesz(_kihagyott, "Kihagyott helyek", 0),
            MargoFelul = Mm(_margoFelul, "Felső margó"), MargoOldalt = Mm(_margoOldalt, "Oldalsó margó"), Koz = Mm(_koz, "Köz"),
        };
        var formatum = (CimkeKodFormatum)_formatum.SelectedValue!;
        var kijelolt = _tabla.SelectedItems.Cast<object>().ToList();
        if (kijelolt.Count == 0) throw new ArgumentException(_betoltott == Eszkozok ? "Jelölj ki legalább egy eszközt." : "Jelölj ki legalább egy helyiséget.");
        (string utvonal, object keres, string nev) = _betoltott switch
        {
            Eszkozok => (ApiUtvonalak.EszkozCimkek, (object)new EszkozCimkeKeres(kijelolt.Cast<EszkozListaElem>().Select(e => e.Id).ToList(), null, formatum, elrendezes), "eszkozcimkek.pdf"),
            HelyisegEszkozei => (ApiUtvonalak.EszkozCimkek, new EszkozCimkeKeres(null, ((HelyisegKezelesAdat)kijelolt[0]).Id, formatum, elrendezes), "helyiseg_eszkozcimkek.pdf"),
            _ => (ApiUtvonalak.HelyisegCimkek, new HelyisegCimkeKeres(kijelolt.Cast<HelyisegKezelesAdat>().Select(h => h.Id).ToList(), formatum, elrendezes), "helyisegcimkek.pdf"),
        };
        var dialog = new SaveFileDialog { FileName = nev, Filter = "PDF (*.pdf)|*.pdf", AddExtension = true };
        if (dialog.ShowDialog(Application.Current.MainWindow) != true) return;
        await File.WriteAllBytesAsync(dialog.FileName, await Api.FajlKeresAsync(utvonal, keres));
        Jelzes($"A címkeív elkészült: {dialog.FileName}");
        if (_megnyit.IsChecked != true) return;
        try { Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true }); }
        catch (System.ComponentModel.Win32Exception) { Jelzes($"A címkeív elkészült: {dialog.FileName} (nincs PDF-megjelenítő a megnyitáshoz)."); }
    }

    private static int Egesz(TextBox mezo, string nev, int min) => int.TryParse(mezo.Text.Trim(), out var szam) && szam >= min
        ? szam : throw new ArgumentException($"{nev}: legalább {min} egész számot adj meg.");

    private static double Mm(TextBox mezo, string nev) =>
        double.TryParse(mezo.Text.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var mm) && mm >= 0
            ? mm : throw new ArgumentException($"{nev}: nem negatív számot adj meg milliméterben.");
}
