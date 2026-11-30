using System.Collections;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Leltarkezelo.Client.Szolgaltatasok;
using Microsoft.Win32;

namespace Leltarkezelo.Client.Views.Kezeles;

public sealed record Valasztek(object? Ertek, string Nev)
{
    public override string ToString() => Nev;
}

/// <summary>Közös WPF vezérlők; csak megjelenítés és adatbevitel, üzleti számítás nélkül.</summary>
public static class Ui
{
    public static string Nev(object? ertek) => ertek?.ToString() switch
    {
        null => "–", "Eves" => "Éves", "Rendkivuli" => "Rendkívüli", "Lezart" => "Lezárt",
        "Hianyzik" => "Hiányzik", "Reszleges" => "Részleges", "Tobblet" => "Többlet",
        "MasKorzetben" => "Más körzetben", "NemElvart" => "Nem elvárt", "MasKorzet" => "Más körzet",
        "UjHiany" => "Új hiány", "TartosHiany" => "Tartós hiány", "Megkerult" => "Megkerült",
        "AllapotValtozott" => "Állapotváltozás", "UjTetel" => "Új tétel", "KikerultTetel" => "Kikerült tétel",
        "Valtozatlan" => "Változatlan", "Kozvetlen" => "Közvetlen", "Feltetelezett" => "Feltételezett",
        "IsmeretlenKod" => "Ismeretlen kód", "Ismetelt" => "Ismételt", "NemAktiv" => "Nem aktív",
        "Beillesztes" => "Beillesztés", "Kezi" => "Kézi", "Olvaso" => "Olvasó", "Ok" => "Rendben",
        "Folyamatban" => "Folyamatban", "LETREHOZAS" => "Létrehozás", "MODOSITAS" => "Módosítás",
        "TORLES" => "Törlés", "GENERALAS" => "Generálás", var szoveg => szoveg,
    };

    public static TextBlock Szoveg(string szoveg = "") => new()
    { Text = szoveg, TextWrapping = TextWrapping.Wrap, Margin = new(4, 5, 4, 5) };

    public static TextBox Bevitel(string nev, string? ertek = null, int hossz = 1000)
    {
        var mez = new TextBox { Text = ertek ?? "", MinWidth = 140, MaxLength = hossz };
        AutomationProperties.SetName(mez, nev);
        return mez;
    }

    public static ComboBox Valaszto(string nev, IEnumerable<Valasztek>? elemek = null)
    {
        var mez = new ComboBox { MinWidth = 150, MaxWidth = 360, DisplayMemberPath = "Nev", SelectedValuePath = "Ertek" };
        AutomationProperties.SetName(mez, nev);
        if (elemek is not null) Feltolt(mez, elemek);
        return mez;
    }

    public static void Feltolt(ComboBox mez, IEnumerable<Valasztek> elemek, object? kivalasztott = null)
    {
        var lista = elemek.ToList();
        mez.ItemsSource = lista;
        mez.SelectedItem = lista.FirstOrDefault(e => Equals(e.Ertek, kivalasztott)) ?? lista.FirstOrDefault();
    }

    public static IEnumerable<Valasztek> Enumok<T>(bool mind = true) where T : struct, Enum =>
        (mind ? new[] { new Valasztek(null, "Mind") } : []).Concat(Enum.GetValues<T>().Select(e => new Valasztek(e, Nev(e))));
    public static long? Id(ComboBox mez) => mez.SelectedValue is long id ? id : null;
    public static T? EnumErtek<T>(ComboBox mez) where T : struct => mez.SelectedValue is T e ? e : null;
    public static DateOnly? Nap(DatePicker mez) => mez.SelectedDate is { } nap ? DateOnly.FromDateTime(nap) : null;
    public static long? Azonosito(TextBox mez) => string.IsNullOrWhiteSpace(mez.Text) ? null
        : long.TryParse(mez.Text, out var id) && id > 0 ? id : throw new ArgumentException("Az azonosító pozitív egész szám legyen.");
    public static int Pozitiv(string szoveg, string nev) => int.TryParse(szoveg, out var szam) && szam > 0
        ? szam : throw new ArgumentException($"{nev}: pozitív egész számot adj meg.");
    public static decimal? Penz(TextBox mez) => string.IsNullOrWhiteSpace(mez.Text) ? null
        : decimal.TryParse(mez.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out var osszeg) && osszeg >= 0
            ? osszeg : throw new ArgumentException("Az érték nem negatív pénzösszeg legyen.");

    public static DatePicker Datum(string nev, DateTime? ertek = null)
    {
        var mez = new DatePicker { SelectedDate = ertek, Margin = new(4), MinWidth = 145, Language = System.Windows.Markup.XmlLanguage.GetLanguage("hu-HU") };
        AutomationProperties.SetName(mez, nev);
        // A hibás beírás ne használja észrevétlenül a korábbi érvényes dátumot.
        mez.DateValidationError += (_, _) => mez.SelectedDate = null;
        return mez;
    }

    public static FrameworkElement Mezo(string cim, FrameworkElement vezerlo)
    {
        var panel = new StackPanel { Margin = new(0, 3, 10, 3), MinWidth = 155 };
        var label = Szoveg(cim); label.FontSize = 12; label.Foreground = Brushes.SlateGray;
        panel.Children.Add(label); panel.Children.Add(vezerlo); return panel;
    }

    public static Button Gomb(string cim, Func<Task> muvelet)
    {
        var gomb = new Button { Content = cim, VerticalAlignment = VerticalAlignment.Bottom };
        AutomationProperties.SetName(gomb, cim);
        gomb.Click += async (_, _) => await muvelet();
        return gomb;
    }

    public static DataGrid Tabla(params (string Cim, string Mezo)[] oszlopok)
    {
        var tabla = new DataGrid { EnableRowVirtualization = true, EnableColumnVirtualization = true, MinHeight = 100, CanUserSortColumns = false };
        foreach (var (cim, mezo) in oszlopok)
            tabla.Columns.Add(new DataGridTextColumn { Header = cim, Binding = new Binding(mezo) { Converter = new AdatKonverter() },
                Width = cim is "Megnevezés" or "Eszköz" or "Hiba" ? new DataGridLength(1, DataGridLengthUnitType.Star) : DataGridLength.Auto,
                MinWidth = cim is "Megnevezés" or "Eszköz" ? 230 : 70 });
        OszlopValaszto(tabla);
        return tabla;
    }

    public static void OszlopValaszto(DataGrid tabla)
    {
        var menu = new ContextMenu();
        menu.Opened += (_, _) =>
        {
            menu.Items.Clear();
            foreach (var oszlop in tabla.Columns)
            {
                var elem = new MenuItem { Header = oszlop.Header ?? "Művelet", IsCheckable = true, IsChecked = oszlop.Visibility == Visibility.Visible };
                elem.Click += (_, _) => oszlop.Visibility = elem.IsChecked ? Visibility.Visible : Visibility.Collapsed;
                menu.Items.Add(elem);
            }
        };
        tabla.ContextMenu = menu; tabla.ToolTip = "Jobb kattintás: megjelenő oszlopok kiválasztása";
    }

    public static Border Kartya(UIElement tartalom) => new() { Child = tartalom, Padding = new(12), Margin = new(0, 0, 0, 10),
        Background = Brushes.White, CornerRadius = new(8), BorderBrush = Brushes.LightGray, BorderThickness = new(1) };
    public static ScrollViewer Gorget(UIElement tartalom) => new() { Content = tartalom, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled };
    public static bool Megerosit(string cim, string kerdes)
    {
        var ablak = new Window { Title = cim, Owner = Application.Current.MainWindow, Width = 520,
            SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.NoResize, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var panel = new StackPanel { Margin = new(20) }; ablak.Content = panel; panel.Children.Add(Szoveg(kerdes));
        var gombok = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right, Margin = new(0, 15, 0, 0) };
        var megse = Gomb("Mégse", () => { ablak.DialogResult = false; return Task.CompletedTask; }); megse.IsCancel = true; megse.IsDefault = true;
        gombok.Children.Add(megse); gombok.Children.Add(Gomb("Igen, folytatom", () => { ablak.DialogResult = true; return Task.CompletedTask; }));
        panel.Children.Add(gombok); return ablak.ShowDialog() == true;
    }

    public static async Task MentFajlt(ApiKliens api, string utvonal, string nev, object? szuro = null)
    {
        var pdf = nev.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase);
        var dialog = new SaveFileDialog { FileName = nev, Filter = pdf ? "PDF (*.pdf)|*.pdf" : "Excel (*.xlsx)|*.xlsx", AddExtension = true };
        if (dialog.ShowDialog(Application.Current.MainWindow) != true) return;
        var adat = await api.FajlAsync(utvonal, szuro);
        await File.WriteAllBytesAsync(dialog.FileName, adat);
    }

    private sealed class AdatKonverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) => value switch
        {
            null => "–", DateTime ido => ViewModels.Minositesek.HelyiIdo(ido).ToString("yyyy.MM.dd. HH:mm:ss"),
            DateOnly nap => nap.ToString("yyyy.MM.dd."), bool igen => igen ? "Igen" : "Nem",
            Enum e => Nev(e), IEnumerable<string> lista => string.Join(", ", lista), _ => value,
        };
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}

/// <summary>Az API-műveletek közös UI-életciklusa: betöltés, tiltás, hibajelzés és újrapróbálás.</summary>
public abstract class ApiOldal : UserControl
{
    protected readonly ApiKliens Api;
    protected readonly Munkamenet Munkamenet;
    protected readonly WrapPanel Eszkoztar = new();
    protected readonly DockPanel Kozep = new();
    protected readonly TextBlock Uzenet = Ui.Szoveg();
    private readonly DockPanel _munka = new();
    private readonly ProgressBar _folyamat = new() { Height = 4, IsIndeterminate = true, Visibility = Visibility.Collapsed };
    private bool _fut;
    protected bool Toltes => _fut;

    protected ApiOldal(ApiKliens api, Munkamenet munkamenet)
    {
        Api = api; Munkamenet = munkamenet;
        var root = new DockPanel(); Content = root;
        AutomationProperties.SetAutomationId(Uzenet, "ApiOldalUzenet");
        DockPanel.SetDock(_folyamat, Dock.Top); root.Children.Add(_folyamat);
        DockPanel.SetDock(Uzenet, Dock.Top); root.Children.Add(Uzenet);
        root.Children.Add(_munka);
        var toolbar = Ui.Kartya(Eszkoztar); DockPanel.SetDock(toolbar, Dock.Top); _munka.Children.Add(toolbar);
        _munka.Children.Add(Kozep);
        Loaded += async (_, _) => await Futtat(Frissites);
    }

    protected abstract Task Frissites();
    protected Button Muvelet(string cim, Func<Task> muvelet) => Ui.Gomb(cim, () => Futtat(muvelet));
    protected void Jelzes(string szoveg) { Uzenet.Foreground = Brushes.DarkSlateBlue; Uzenet.Text = szoveg; }
    public async Task Futtat(Func<Task> muvelet)
    {
        if (_fut) return;
        _fut = true; _munka.IsEnabled = false; _folyamat.Visibility = Visibility.Visible; Uzenet.Text = "";
        try { await muvelet(); }
        catch (Exception ex) when (ex is ApiHiba or ArgumentException or IOException or UnauthorizedAccessException)
        { Uzenet.Foreground = Brushes.Firebrick; Uzenet.Text = ex.Message; }
        finally { _fut = false; _munka.IsEnabled = true; _folyamat.Visibility = Visibility.Collapsed; }
    }
}

/// <summary>Görgethető adatbeviteli ablak, aszinkron mentéssel; szerverhiba esetén nyitva marad.</summary>
public class UrlapAblak : Window
{
    public StackPanel Mezok { get; } = new();
    private readonly TextBlock _hiba = Ui.Szoveg();
    private readonly DockPanel _munka = new();
    private readonly Button _ment;
    public Func<Task>? Mentes { get; set; }
    public Func<Task>? Betoltes { get; set; }
    public bool Sikeres { get; private set; }
    public UrlapAblak(string cim, bool mentheto = true)
    {
        Title = cim; Width = 850; Height = 710; MinWidth = 600; MinHeight = 450;
        Owner = Application.Current.MainWindow; WindowStartupLocation = WindowStartupLocation.CenterOwner;
        Language = System.Windows.Markup.XmlLanguage.GetLanguage("hu-HU"); Background = Brushes.White;
        var root = new DockPanel { Margin = new(16) }; Content = root;
        AutomationProperties.SetAutomationId(_hiba, "UrlapHiba");
        DockPanel.SetDock(_hiba, Dock.Top); root.Children.Add(_hiba); root.Children.Add(_munka);
        var footer = new WrapPanel { HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(footer, Dock.Bottom); _munka.Children.Add(footer);
        _ment = Ui.Gomb("Mentés", async () => await Futtat(async () =>
        { if (Mentes is not null) { await Mentes(); Sikeres = true; DialogResult = true; } }));
        _ment.Visibility = mentheto ? Visibility.Visible : Visibility.Collapsed;
        footer.Children.Add(_ment);
        footer.Children.Add(Ui.Gomb("Bezárás", () => { Close(); return Task.CompletedTask; }));
        _munka.Children.Add(Ui.Gorget(Mezok));
        Loaded += async (_, _) => { if (Betoltes is not null) await Futtat(Betoltes); };
    }
    public async Task Futtat(Func<Task> muvelet)
    {
        if (!_munka.IsEnabled) return;
        _munka.IsEnabled = false; _hiba.Text = "Betöltés…"; _hiba.Foreground = Brushes.SlateGray;
        try { await muvelet(); _hiba.Text = ""; }
        catch (Exception ex) when (ex is ApiHiba or ArgumentException or IOException or UnauthorizedAccessException)
        { _hiba.Text = ex.Message; _hiba.Foreground = Brushes.Firebrick; }
        finally { _munka.IsEnabled = true; _ment.IsEnabled = Mentes is not null; }
    }
}
