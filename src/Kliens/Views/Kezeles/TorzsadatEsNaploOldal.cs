using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Leltarkezelo.Client.Szolgaltatasok;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Naplo;
using LeltarKezelo.Kozos.Torzsadatok;

namespace Leltarkezelo.Client.Views.Kezeles;

public sealed class TorzsadatOldal : ApiOldal
{
    private readonly ComboBox _tipus = Ui.Valaszto("Törzsadat típusa",
        [new("hely", "Helyiségek"), new("felelos", "Felelős személyek"), new("tipus", "Eszköztípusok"), new("korzet", "Leltárkörzetek")]);
    private readonly Border _kartya = Ui.Kartya(new Grid());
    private DataGrid _tabla = Ui.Tabla();
    private string _betoltott = "hely";
    private List<EszkozTipusKezelesAdat> _tipusok = [];
    public TorzsadatOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        Eszkoztar.Children.Add(Ui.Mezo("Adatkör", _tipus)); Eszkoztar.Children.Add(Muvelet("Megnyitás / frissítés", Frissites));
        Eszkoztar.Children.Add(Muvelet("Új törzsadat", () => Szerkeszt(false)));
        Eszkoztar.Children.Add(Muvelet("Kijelölt szerkesztése", () => Szerkeszt(true)));
        Kozep.Children.Add(_kartya);
    }
    protected override async Task Frissites()
    {
        if (!Munkamenet.Importalhat) throw new ArgumentException("Törzsadatkezeléshez Admin vagy Leltárfelelős szerepkör szükséges.");
        _betoltott = (string?)_tipus.SelectedValue ?? "hely";
        switch (_betoltott)
        {
            case "hely":
                _tabla = Ui.Tabla(("Épület", "Epulet"), ("Szobaszám", "Szobaszam"), ("Emelet", "Emelet"),
                    ("Megnevezés", "Megnevezes"), ("Vonalkód", "Vonalkod"), ("Aktív", "Aktiv"), ("Eszközök", "Eszkozok"));
                _tabla.ItemsSource = await Api.AdatokAsync<List<HelyisegKezelesAdat>>(ApiUtvonalak.HelyisegKezeles); break;
            case "felelos":
                _tabla = Ui.Tabla(("Név", "Nev"), ("Azonosító", "Azonosito"), ("E-mail", "Email"),
                    ("Szervezeti egység", "SzervezetiEgyseg"), ("Aktív", "Aktiv"), ("Eszközök", "Eszkozok"));
                _tabla.ItemsSource = await Api.AdatokAsync<List<FelelosKezelesAdat>>(ApiUtvonalak.FelelosKezeles); break;
            case "korzet":
                _tabla = Ui.Tabla(("Kód", "Kod"), ("Megnevezés", "Nev"), ("Szervezeti egység", "SzervezetiEgyseg"), ("Aktív", "Aktiv"), ("Eszközök", "Eszkozok"));
                _tabla.ItemsSource = await Api.AdatokAsync<List<LeltarkorzetKezelesAdat>>(ApiUtvonalak.LeltarkorzetKezeles); break;
            default:
                _tipusok = await Api.AdatokAsync<List<EszkozTipusKezelesAdat>>(ApiUtvonalak.EszkozTipusKezeles);
                _tabla = Ui.Tabla(("Típus", "Nev"), ("Szülőtípus azonosítója", "SzuloId"), ("Aktív", "Aktiv"), ("Eszközök", "Eszkozok"), ("Altípusok", "Altipusok"));
                _tabla.ItemsSource = _tipusok; break;
        }
        _kartya.Child = _tabla;
        Jelzes($"{_tabla.Items.Count} törzsadat. Az inaktiválás megőrzi az előzményeket. A használatban lévő adatok inaktiválása korlátozott.");
    }
    private async Task Szerkeszt(bool meglevo)
    {
        if (_betoltott != (string?)_tipus.SelectedValue) await Frissites();
        if (meglevo && _tabla.SelectedItem is null) throw new ArgumentException("Válassz egy sort a listából.");
        var ablak = new UrlapAblak(meglevo ? "Törzsadat szerkesztése" : "Új törzsadat");
        var aktiv = new CheckBox { Content = "Aktív", IsChecked = true };
        void Mezo(string cim, FrameworkElement elem) => ablak.Mezok.Children.Add(Ui.Mezo(cim, elem));
        switch (_betoltott)
        {
            case "hely":
                var h = meglevo ? (HelyisegKezelesAdat)_tabla.SelectedItem : null;
                var epulet = Ui.Bevitel("Épület", h?.Epulet, HelyisegMentes.MaxEpuletHossz);
                var szoba = Ui.Bevitel("Szobaszám", h?.Szobaszam, HelyisegMentes.MaxSzobaszamHossz);
                var emelet = Ui.Bevitel("Emelet", h?.Emelet, HelyisegMentes.MaxEmeletHossz);
                var nev = Ui.Bevitel("Helyiség megnevezése", h?.Megnevezes, HelyisegMentes.MaxMegnevezesHossz);
                var kod = Ui.Bevitel("Helyiség vonalkódja", h?.Vonalkod, HelyisegMentes.MaxVonalkodHossz);
                aktiv.IsChecked = h?.Aktiv ?? true;
                Mezo("Épület *", epulet); Mezo("Szobaszám *", szoba); Mezo("Emelet", emelet); Mezo("Megnevezés", nev); Mezo("Vonalkód", kod);
                ablak.Mentes = async () =>
                {
                    if (string.IsNullOrWhiteSpace(epulet.Text) || string.IsNullOrWhiteSpace(szoba.Text)) throw new ArgumentException("Az épület és a szobaszám kötelező.");
                    await Api.MentesAsync<HelyisegKezelesAdat>(h is null ? ApiUtvonalak.Helyisegek : ApiUtvonalak.Helyiseg(h.Id),
                        new HelyisegMentes(epulet.Text, szoba.Text, emelet.Text, nev.Text, kod.Text, aktiv.IsChecked == true), h is not null);
                };
                break;
            case "felelos":
                var f = meglevo ? (FelelosKezelesAdat)_tabla.SelectedItem : null;
                var fn = Ui.Bevitel("Felelős neve", f?.Nev, FelelosMentes.MaxNevHossz);
                var az = Ui.Bevitel("Felelős azonosítója", f?.Azonosito, FelelosMentes.MaxAzonositoHossz);
                var email = Ui.Bevitel("E-mail", f?.Email, FelelosMentes.MaxEmailHossz);
                var szervezet = Ui.Bevitel("Szervezeti egység", f?.SzervezetiEgyseg, FelelosMentes.MaxEgysegHossz);
                aktiv.IsChecked = f?.Aktiv ?? true;
                Mezo("Név *", fn); Mezo("Azonosító", az); Mezo("E-mail", email); Mezo("Szervezeti egység", szervezet);
                ablak.Mentes = async () =>
                {
                    if (string.IsNullOrWhiteSpace(fn.Text)) throw new ArgumentException("A név kötelező.");
                    await Api.MentesAsync<FelelosKezelesAdat>(f is null ? ApiUtvonalak.Felelosok : ApiUtvonalak.Felelos(f.Id),
                        new FelelosMentes(fn.Text, az.Text, email.Text, szervezet.Text, aktiv.IsChecked == true), f is not null);
                };
                break;
            case "korzet":
                var k = meglevo ? (LeltarkorzetKezelesAdat)_tabla.SelectedItem : null;
                var kkod = Ui.Bevitel("Körzet kódja", k?.Kod, LeltarkorzetMentes.MaxKodHossz);
                var knev = Ui.Bevitel("Körzet megnevezése", k?.Nev, LeltarkorzetMentes.MaxNevHossz);
                var kegyseg = Ui.Bevitel("Szervezeti egység", k?.SzervezetiEgyseg, LeltarkorzetMentes.MaxEgysegHossz);
                aktiv.IsChecked = k?.Aktiv ?? true;
                // A SAP-lista „Telephely” oszlopának értéke (pl. 2620000000) körzetkódként vehető fel (D-056).
                Mezo("Kód * (SAP-listánál a Telephely értéke)", kkod); Mezo("Megnevezés *", knev); Mezo("Szervezeti egység", kegyseg);
                ablak.Mentes = async () =>
                {
                    if (string.IsNullOrWhiteSpace(kkod.Text) || string.IsNullOrWhiteSpace(knev.Text)) throw new ArgumentException("A kód és a megnevezés kötelező.");
                    await Api.MentesAsync<LeltarkorzetKezelesAdat>(k is null ? ApiUtvonalak.Leltarkorzetek : ApiUtvonalak.Leltarkorzet(k.Id),
                        new LeltarkorzetMentes(kkod.Text.Trim(), knev.Text.Trim(), kegyseg.Text, aktiv.IsChecked == true), k is not null);
                };
                break;
            default:
                var t = meglevo ? (EszkozTipusKezelesAdat)_tabla.SelectedItem : null;
                var tn = Ui.Bevitel("Típus neve", t?.Nev, EszkozTipusMentes.MaxNevHossz);
                var szulo = Ui.Valaszto("Szülőtípus");
                Ui.Feltolt(szulo, new[] { new Valasztek(null, "Nincs szülő (főtípus)") }.Concat(_tipusok.Where(k => k.Id != t?.Id).Select(k => new Valasztek(k.Id, k.Nev))), t?.SzuloId);
                aktiv.IsChecked = t?.Aktiv ?? true; Mezo("Típus neve *", tn); Mezo("Szülőtípus", szulo);
                ablak.Mentes = async () =>
                {
                    if (string.IsNullOrWhiteSpace(tn.Text)) throw new ArgumentException("A típus neve kötelező.");
                    await Api.MentesAsync<EszkozTipusKezelesAdat>(t is null ? ApiUtvonalak.EszkozTipusok : ApiUtvonalak.EszkozTipus(t.Id),
                        new EszkozTipusMentes(tn.Text, Ui.Id(szulo), aktiv.IsChecked == true), t is not null);
                };
                break;
        }
        ablak.Mezok.Children.Add(aktiv);
        if (ablak.ShowDialog() == true) await Frissites();
    }
}

public sealed record AuditSor(NaploElem Adat)
{
    public long Id => Adat.Id;
    public DateTime Idopont => Adat.Idopont;
    public string Entitas => Adat.Entitas;
    public long EntitasId => Adat.EntitasId;
    public string Muvelet => Ui.Nev(Adat.Muvelet);
    public string? Felhasznalo => Adat.Felhasznalo;
    public string Regi => Ertekek(Adat.RegiErtekJson);
    public string Uj => Ertekek(Adat.UjErtekJson);
    private static string Ertekek(string? json)
    {
        if (string.IsNullOrWhiteSpace(json)) return "–";
        try
        {
            using var doc = JsonDocument.Parse(json);
            if (doc.RootElement.ValueKind != JsonValueKind.Object) return doc.RootElement.ToString();
            return string.Join(Environment.NewLine, doc.RootElement.EnumerateObject().Select(p => $"{p.Name}: {p.Value}"));
        }
        catch (JsonException) { return json; }
    }
}

public sealed class AuditOldal : ApiOldal
{
    private readonly TextBox _entitas = Ui.Bevitel("Entitás neve"), _entitasId = Ui.Bevitel("Rekord azonosítója"), _felhasznalo = Ui.Bevitel("Felhasználó azonosítója");
    private readonly DatePicker _tol = Ui.Datum("Napló kezdete"), _ig = Ui.Datum("Napló vége");
    private readonly DataGrid _tabla = Ui.Tabla(("Időpont", "Idopont"), ("Entitás", "Entitas"), ("Rekord", "EntitasId"), ("Művelet", "Muvelet"), ("Felhasználó", "Felhasznalo"));
    private readonly TextBox _regi = Ui.Bevitel("Korábbi értékek"), _uj = Ui.Bevitel("Új értékek");
    private readonly Lapozas _lap;
    private NaploSzuro _szuro = new();
    public AuditOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        _lap = new(() => Futtat(Lista));
        Eszkoztar.Children.Add(Ui.Mezo("Entitás (pl. Eszkoz)", _entitas));
        Eszkoztar.Children.Add(Ui.Mezo("Rekordazonosító", _entitasId)); Eszkoztar.Children.Add(Ui.Mezo("Felhasználóazonosító", _felhasznalo));
        Eszkoztar.Children.Add(Ui.Mezo("Ettől a naptól", _tol)); Eszkoztar.Children.Add(Ui.Mezo("Eddig a napig", _ig));
        Eszkoztar.Children.Add(Muvelet("Szűrés / frissítés", Frissites));
        var reszlet = new Grid { Height = 145 }; reszlet.ColumnDefinitions.Add(new()); reszlet.ColumnDefinitions.Add(new());
        foreach (var t in new[] { _regi, _uj }) { t.IsReadOnly = true; t.AcceptsReturn = true; t.VerticalScrollBarVisibility = ScrollBarVisibility.Auto; }
        reszlet.Children.Add(Ui.Mezo("Régi értékek", _regi)); var ujPanel = Ui.Mezo("Új értékek", _uj); Grid.SetColumn(ujPanel, 1); reszlet.Children.Add(ujPanel);
        _regi.Height = _uj.Height = 105;
        _tabla.SelectionChanged += (_, _) => { var sor = _tabla.SelectedItem as AuditSor; _regi.Text = sor?.Regi ?? ""; _uj.Text = sor?.Uj ?? ""; };
        DockPanel.SetDock(_lap.Nezet, Dock.Bottom); Kozep.Children.Add(_lap.Nezet);
        DockPanel.SetDock(reszlet, Dock.Bottom); Kozep.Children.Add(reszlet); Kozep.Children.Add(Ui.Kartya(_tabla));
    }
    protected override Task Frissites()
    {
        if (_tol.SelectedDate > _ig.SelectedDate) throw new ArgumentException("A záródátum nem lehet korábbi a kezdődátumnál.");
        _szuro = new() { Entitas = _entitas.Text, EntitasId = Ui.Azonosito(_entitasId), FelhasznaloId = Ui.Azonosito(_felhasznalo),
            Tol = _tol.SelectedDate?.ToUniversalTime(), Ig = _ig.SelectedDate?.AddDays(1).AddTicks(-1).ToUniversalTime() };
        _lap.Oldal = 1; return Lista();
    }
    private async Task Lista()
    {
        var lista = await Api.AdatokAsync<LapozottLista<NaploElem>>(ApiUtvonalak.AuditNaplo, _szuro with { Oldal = _lap.Oldal, OldalMeret = _lap.OldalMeret });
        _tabla.ItemsSource = lista.Elemek.Select(a => new AuditSor(a)).ToList(); _lap.Frissit(lista.Osszesen, lista.OldalakSzama);
        Jelzes("Válassz egy naplósort a korábbi és új mezőértékek megtekintéséhez.");
    }
}
