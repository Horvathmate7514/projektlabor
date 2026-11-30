using System.Windows;
using System.Windows.Controls;
using Leltarkezelo.Client.Szolgaltatasok;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Leltar;

namespace Leltarkezelo.Client.Views.Kezeles;

public sealed class Lapozas
{
    public WrapPanel Nezet { get; } = new();
    public int Oldal { get; set; } = 1;
    public ComboBox Meret { get; } = Ui.Valaszto("Oldalméret", new[] { 25, 50, 100, 200 }.Select(m => new Valasztek(m, m.ToString())));
    public int OldalMeret => Meret.SelectedValue is int meret ? meret : 50;
    private int _oldalak;
    private readonly TextBlock _szoveg = Ui.Szoveg();
    private readonly List<Button> _gombok = [];
    public Lapozas(Func<Task> betoltes)
    {
        Meret.SelectedValue = 50;
        Nezet.Children.Add(Ui.Mezo("Oldalméret", Meret));
        foreach (var (cim, irany) in new[] { ("« Első", 0), ("‹ Előző", -1), ("Következő ›", 1), ("Utolsó »", 2) })
        {
            var gomb = Ui.Gomb(cim, async () =>
            {
                var regi = Oldal;
                Oldal = irany switch { 0 => 1, -1 => Math.Max(1, Oldal - 1), 2 => Math.Max(1, _oldalak), _ => Math.Min(_oldalak, Oldal + 1) };
                try { await betoltes(); } catch { Oldal = regi; throw; }
            });
            _gombok.Add(gomb); Nezet.Children.Add(gomb);
        }
        Nezet.Children.Add(_szoveg);
        Meret.SelectionChanged += async (_, _) => { Oldal = 1; await betoltes(); };
        Frissit(0, 0);
    }
    public void Frissit(int osszesen, int oldalak)
    {
        _oldalak = oldalak;
        _szoveg.Text = osszesen == 0 ? "Nincs találat." : $"{Oldal}/{oldalak}. oldal · {osszesen} találat";
        _gombok[0].IsEnabled = _gombok[1].IsEnabled = Oldal > 1;
        _gombok[2].IsEnabled = _gombok[3].IsEnabled = Oldal < oldalak;
    }
}

public sealed class IdoszakokOldal : ApiOldal
{
    private readonly ComboBox _statusz = Ui.Valaszto("Időszak állapota", Ui.Enumok<LeltarIdoszakStatusz>());
    private readonly DataGrid _tabla = Ui.Tabla(("Megnevezés", "Megnevezes"), ("Típus", "Tipus"), ("Állapot", "Statusz"),
        ("Kezdete", "Kezdete"), ("Vége", "Vege"), ("Elvárt tételek", "ElvartTetelekSzama"), ("Lezárva", "Lezarva"));
    private readonly Button _nyit, _zar;
    public IdoszakokOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        Eszkoztar.Children.Add(Ui.Mezo("Állapot", _statusz));
        Eszkoztar.Children.Add(Muvelet("Szűrés / frissítés", Frissites));
        _nyit = Muvelet("Időszak megnyitása", () => AllapotValtas(true));
        _zar = Muvelet("Időszak lezárása", () => AllapotValtas(false));
        if (session.Importalhat)
        {
            Eszkoztar.Children.Add(Muvelet("Új időszak", Uj));
            Eszkoztar.Children.Add(_nyit); Eszkoztar.Children.Add(_zar);
        }
        else Jelzes("Az időszakok megtekinthetők. Kezelésükhöz Admin vagy Leltárfelelős szerepkör szükséges.");
        _tabla.SelectionChanged += (_, _) => Gombok();
        Kozep.Children.Add(Ui.Kartya(_tabla)); Gombok();
    }
    private void Gombok()
    {
        _nyit.IsEnabled = _tabla.SelectedItem is LeltarIdoszakAdat { Statusz: LeltarIdoszakStatusz.Tervezett };
        _zar.IsEnabled = _tabla.SelectedItem is LeltarIdoszakAdat { Statusz: LeltarIdoszakStatusz.Nyitott };
    }
    protected override async Task Frissites()
    {
        var id = (_tabla.SelectedItem as LeltarIdoszakAdat)?.Id;
        var lista = await Api.LeltarIdoszakokAsync(Ui.EnumErtek<LeltarIdoszakStatusz>(_statusz));
        _tabla.ItemsSource = lista;
        _tabla.SelectedItem = lista.FirstOrDefault(i => i.Id == id) ?? lista.FirstOrDefault(); Gombok();
        Jelzes($"{lista.Count} leltáridőszak. A lezárt időszakok nem nyithatók meg újra.");
    }
    private async Task Uj()
    {
        var ablak = new UrlapAblak("Új leltáridőszak");
        var nev = Ui.Bevitel("Megnevezés", hossz: 200);
        var tipus = Ui.Valaszto("Leltártípus", Ui.Enumok<LeltarIdoszakTipus>(false));
        var kezdet = Ui.Datum("Kezdete", DateTime.Today); var veg = Ui.Datum("Vége");
        LeltarIdoszakAdat? uj = null;
        ablak.Mezok.Children.Add(Ui.Mezo("Megnevezés *", nev));
        ablak.Mezok.Children.Add(Ui.Mezo("Típus", tipus));
        ablak.Mezok.Children.Add(Ui.Mezo("Kezdete *", kezdet)); ablak.Mezok.Children.Add(Ui.Mezo("Vége (opcionális)", veg));
        ablak.Mentes = async () =>
        {
            if (string.IsNullOrWhiteSpace(nev.Text) || Ui.Nap(kezdet) is not { } nap)
                throw new ArgumentException("A megnevezés és az érvényes kezdődátum kötelező.");
            if (Ui.Nap(veg) is { } vege && vege < nap) throw new ArgumentException("A vége nem lehet korábbi a kezdeténél.");
            uj = await Api.MentesAsync<LeltarIdoszakAdat>(ApiUtvonalak.LeltarIdoszakok,
                new LeltarIdoszakLetrehozas(nev.Text.Trim(), Ui.EnumErtek<LeltarIdoszakTipus>(tipus)!.Value, nap, Ui.Nap(veg)));
        };
        if (ablak.ShowDialog() == true)
        {
            _statusz.SelectedIndex = 0; await Frissites();
            _tabla.SelectedItem = _tabla.Items.Cast<LeltarIdoszakAdat>().FirstOrDefault(i => i.Id == uj?.Id);
        }
    }
    private async Task AllapotValtas(bool nyitas)
    {
        if (_tabla.SelectedItem is not LeltarIdoszakAdat i) return;
        if (!Ui.Megerosit(nyitas ? "Időszak megnyitása" : "Időszak lezárása", $"{i.Megnevezes}\n\n" +
            (nyitas ? "A megnyitás rögzíti az elvárt állomány pillanatképét. Folytatod?" : "Lezárás után sem beolvasás, sem sztornó nem rögzíthető. Az időszak nem nyitható meg újra. Folytatod?"))) return;
        try { await Api.MentesAsync<LeltarIdoszakAdat>(nyitas ? ApiUtvonalak.Nyitas(i.Id) : ApiUtvonalak.Lezaras(i.Id), new { }); }
        catch (ApiHiba) { await Frissites(); throw; }
        await Frissites();
    }
}

public sealed class LeolvasasiNaploOldal : ApiOldal
{
    private readonly ComboBox _idoszak = Ui.Valaszto("Napló időszaka"), _korzet = Ui.Valaszto("Napló körzete");
    private readonly CheckBox _sajat = new() { Content = "Csak a saját leolvasásaim", IsChecked = true },
        _sztorno = new() { Content = "Sztornózottakkal együtt" };
    private readonly DataGrid _tabla = Ui.Tabla(("Időpont", "Idopont"), ("Kód", "BeolvasottKod"), ("Eszköz", "EszkozMegnevezes"),
        ("Körzet", "AktivKorzetKod"), ("Mennyiség", "Mennyiseg"), ("Minősítés", "Minosites"),
        ("Sztornózott", "Sztornozva"), ("Bevitel", "BeviteliMod"), ("Felhasználó", "Felhasznalo"));
    private readonly Lapozas _lap;
    private List<LeltarIdoszakAdat> _idoszakok = [];
    private LeolvasasSzuro _szuro = new() { CsakSajat = true };
    private long? _aktivId;
    public LeolvasasiNaploOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        _lap = new(() => Futtat(Lista));
        Eszkoztar.Children.Add(Ui.Mezo("Időszak", _idoszak)); Eszkoztar.Children.Add(Ui.Mezo("Körzet", _korzet));
        Eszkoztar.Children.Add(_sajat); Eszkoztar.Children.Add(_sztorno);
        Eszkoztar.Children.Add(Muvelet("Szűrés alkalmazása", Alkalmaz)); Eszkoztar.Children.Add(Muvelet("Frissítés", Frissites));
        Eszkoztar.Children.Add(Muvelet("Kijelölt leolvasás sztornója", Sztorno));
        Eszkoztar.Children.Add(Muvelet("Leolvasás kiegészítői", async () =>
        { if (_tabla.SelectedItem is LeolvasasListaElem sor) await EszkozAblak.LeolvasasKiegeszitok(Api, Munkamenet, sor.Id); }));
        DockPanel.SetDock(_lap.Nezet, Dock.Bottom); Kozep.Children.Add(_lap.Nezet); Kozep.Children.Add(Ui.Kartya(_tabla));
    }
    protected override async Task Frissites()
    {
        var id = Ui.Id(_idoszak); var korzet = Ui.Id(_korzet);
        var idoszakok = Api.LeltarIdoszakokAsync(null); var korzetek = Api.LeltarkorzetekAsync();
        await Task.WhenAll(idoszakok, korzetek); _idoszakok = await idoszakok;
        Ui.Feltolt(_idoszak, _idoszakok.Select(i => new Valasztek(i.Id, $"{i.Megnevezes} · {Ui.Nev(i.Statusz)}")),
            id ?? _idoszakok.FirstOrDefault(i => i.Statusz == LeltarIdoszakStatusz.Nyitott)?.Id);
        Ui.Feltolt(_korzet, new[] { new Valasztek(null, "Minden jogosult körzet") }.Concat((await korzetek).Where(k => k.Leltarozhato).Select(k => new Valasztek(k.Id, $"{k.Kod} – {k.Nev}"))), korzet);
        await Alkalmaz();
    }
    private Task Alkalmaz()
    {
        _aktivId = Ui.Id(_idoszak); _lap.Oldal = 1;
        _szuro = new() { LeltarkorzetId = Ui.Id(_korzet), CsakSajat = _sajat.IsChecked == true, SztornozottakkalEgyutt = _sztorno.IsChecked == true };
        return Lista();
    }
    private async Task Lista()
    {
        if (_aktivId is not { } id) { _tabla.ItemsSource = null; _lap.Frissit(0, 0); return; }
        var adat = await Api.LeolvasasokAsync(id, _szuro with { Oldal = _lap.Oldal, OldalMeret = _lap.OldalMeret });
        if (adat.OldalakSzama > 0 && adat.Oldal > adat.OldalakSzama) { _lap.Oldal = adat.OldalakSzama; await Lista(); return; }
        _tabla.ItemsSource = adat.Elemek; _lap.Frissit(adat.Osszesen, adat.OldalakSzama);
        Jelzes("A napló a jogosult körzetek leolvasásait mutatja. Sztornó csak nyitott leltárban, a jogosultságodnak megfelelően végezhető.");
    }
    private async Task Sztorno()
    {
        if (_tabla.SelectedItem is not LeolvasasListaElem sor) throw new ArgumentException("Válassz egy leolvasást.");
        if (sor.Sztornozva) throw new ArgumentException("A leolvasás már sztornózott.");
        if (_idoszakok.FirstOrDefault(i => i.Id == _aktivId)?.Statusz != LeltarIdoszakStatusz.Nyitott)
            throw new ArgumentException("Csak nyitott időszak leolvasása sztornózható.");
        var indok = new Parbeszedek().SzovegBekerese("Leolvasás sztornója", $"{sor.BeolvasottKod}\nAdd meg a visszavonás indokát:", SztornoKeres.MaxHossz);
        if (string.IsNullOrWhiteSpace(indok)) return;
        await Api.SztornoAsync(sor.Id, indok.Trim()); await Lista();
    }
}

/// <summary>Az áttekintés és a riportoldal ugyanazokat a szerver által számított adatokat használja.</summary>
public sealed class EredmenyekOldal : ApiOldal
{
    private readonly ComboBox _idoszak = Ui.Valaszto("Eredmények időszaka"), _korzet = Ui.Valaszto("Eredmények körzete"),
        _allapot = Ui.Valaszto("Tételállapot", Ui.Enumok<TetelAllapot>());
    private readonly CheckBox _elteres = new() { Content = "Csak eltérések" };
    private readonly DataGrid _osszesites = Ui.Tabla(("Körzet", "Kod"), ("Megnevezés", "Nev"), ("Elvárt", "ElvartTetelek"),
        ("Rendben", "Rendben"), ("Részleges", "Reszleges"), ("Hiány", "Hianyzik"), ("Többlet", "Tobblet"),
        ("Más körzetben", "MasKorzetben"), ("Ide került", "MasKorzetbolIdeKerult"), ("Nem elvárt", "NemElvart"), ("Ismeretlen", "IsmeretlenKodok"));
    private readonly DataGrid _tetelek = Ui.Tabla(("Azonosító", "EszkozId"), ("Eszköz", "Megnevezes"), ("Állapot", "Allapot"),
        ("Elvárt körzet", "ElvartKorzetKod"), ("Elvárt", "ElvartMennyiseg"), ("Beolvasott", "BeolvasottMennyiseg"),
        ("Saját körzetben", "SajatKorzetben"), ("Hiány", "Hiany"), ("Többlet", "Tobblet"), ("Egység", "MennyisegiEgyseg"),
        ("Talált körzetek", "TalaltKorzetek"), ("Utolsó leolvasás", "UtolsoBeolvasas"), ("Megszűnt", "Megszunt"));
    private readonly Lapozas _lap;
    private readonly TextBlock _szamok = Ui.Szoveg();
    private long? _aktivId;
    private OsszesitesSzuro _szuro = new();
    private List<LeltarIdoszakAdat> _idoszakok = [];
    public EredmenyekOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        _lap = new(() => Futtat(Lista));
        Eszkoztar.Children.Add(Ui.Mezo("Időszak", _idoszak)); Eszkoztar.Children.Add(Ui.Mezo("Körzet", _korzet));
        Eszkoztar.Children.Add(Ui.Mezo("Állapot", _allapot)); Eszkoztar.Children.Add(_elteres);
        Eszkoztar.Children.Add(Muvelet("Szűrés alkalmazása", Alkalmaz)); Eszkoztar.Children.Add(Muvelet("Frissítés", Frissites));
        Eszkoztar.Children.Add(Muvelet("Szűrt lista Excelbe", () => _aktivId is { } id
            ? Ui.MentFajlt(Api, ApiUtvonalak.TetelekExcel(id), $"leltar_{id}.xlsx", _szuro) : Task.CompletedTask));
        if (session.Importalhat)
        {
            Eszkoztar.Children.Add(Muvelet("Lezárt leltár jegyzőkönyve (PDF)", Pdf));
            Eszkoztar.Children.Add(Muvelet("Utólagos elvárt tétel", Utolagos));
        }
        var grid = new Grid(); grid.RowDefinitions.Add(new() { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new() { Height = new GridLength(0.7, GridUnitType.Star), MinHeight = 120 });
        grid.RowDefinitions.Add(new() { Height = new GridLength(1, GridUnitType.Star), MinHeight = 140 });
        grid.Children.Add(_szamok); Grid.SetRow(_osszesites, 1); grid.Children.Add(_osszesites);
        Grid.SetRow(_tetelek, 2); grid.Children.Add(_tetelek);
        DockPanel.SetDock(_lap.Nezet, Dock.Bottom); Kozep.Children.Add(_lap.Nezet); Kozep.Children.Add(Ui.Kartya(grid));
        _tetelek.MouseDoubleClick += async (_, _) => await Futtat(async () =>
        { if (_tetelek.SelectedItem is OsszesitesTetel sor) await EszkozAblak.Megnyit(Api, Munkamenet, sor.EszkozId); });
    }
    protected override async Task Frissites()
    {
        var id = Ui.Id(_idoszak); var korzet = Ui.Id(_korzet);
        _idoszakok = await Api.LeltarIdoszakokAsync(null);
        Ui.Feltolt(_idoszak, _idoszakok.Select(i => new Valasztek(i.Id, $"{i.Megnevezes} · {Ui.Nev(i.Statusz)}")),
            id ?? _idoszakok.FirstOrDefault(i => i.Statusz == LeltarIdoszakStatusz.Nyitott)?.Id);
        Ui.Feltolt(_korzet, new[] { new Valasztek(null, "Minden körzet") }.Concat((await Api.LeltarkorzetekAsync()).Select(k => new Valasztek(k.Id, $"{k.Kod} – {k.Nev}"))), korzet);
        await Alkalmaz();
    }
    private async Task Alkalmaz()
    {
        _aktivId = Ui.Id(_idoszak); _lap.Oldal = 1;
        _szuro = new() { LeltarkorzetId = Ui.Id(_korzet), Allapot = Ui.EnumErtek<TetelAllapot>(_allapot), CsakElteresek = _elteres.IsChecked == true };
        if (_aktivId is not { } id) { _osszesites.ItemsSource = _tetelek.ItemsSource = null; _szamok.Text = "Nincs leltáridőszak."; _lap.Frissit(0, 0); return; }
        var ossz = await Api.AdatokAsync<List<KorzetOsszesites>>(ApiUtvonalak.Osszesites(id));
        _osszesites.ItemsSource = ossz;
        _szamok.Text = $"Elvárt tételek: {ossz.Sum(k => k.ElvartTetelek)} · Rendben: {ossz.Sum(k => k.Rendben)} · Hiányzik: {ossz.Sum(k => k.Hianyzik)} · Részleges: {ossz.Sum(k => k.Reszleges)} · Többlet: {ossz.Sum(k => k.Tobblet)}";
        await Lista();
    }
    private async Task Lista()
    {
        if (_aktivId is not { } id) return;
        var lista = await Api.AdatokAsync<LapozottLista<OsszesitesTetel>>(ApiUtvonalak.Tetelek(id), _szuro with { Oldal = _lap.Oldal, OldalMeret = _lap.OldalMeret });
        _tetelek.ItemsSource = lista.Elemek; _lap.Frissit(lista.Osszesen, lista.OldalakSzama);
        Jelzes("Fent az időszak teljes körzetösszesítője, lent az alkalmazott szűrés tételei. Dupla kattintás: eszközadatlap.");
    }
    private Task Pdf()
    {
        if (_aktivId is not { } id) throw new ArgumentException("Válassz időszakot.");
        if (_idoszakok.First(i => i.Id == id).Statusz != LeltarIdoszakStatusz.Lezart)
            throw new ArgumentException("Jegyzőkönyv csak lezárt leltárról készíthető.");
        return Ui.MentFajlt(Api, ApiUtvonalak.Jegyzokonyv(id), $"leltar_{id}_jegyzokonyv.pdf");
    }
    private async Task Utolagos()
    {
        if (_aktivId is not { } id || _idoszakok.First(i => i.Id == id).Statusz != LeltarIdoszakStatusz.Nyitott)
            throw new ArgumentException("Utólagos tétel csak nyitott időszakhoz vehető fel.");
        var eszkozId = await EszkozValaszto.Valaszt(Api);
        if (eszkozId is null) return;
        if (!Ui.Megerosit("Elvárt állomány bővítése", "Hozzáadod a kiválasztott eszközt a leltár elvárt tételeihez?")) return;
        await Api.MentesAsync<ElvartTetelAdat>(ApiUtvonalak.ElvartTetelek(id), new UtolagosTetelKeres(eszkozId.Value));
        await Alkalmaz();
    }
}

public sealed class OsszevetesOldal : ApiOldal
{
    private readonly ComboBox _korabbi = Ui.Valaszto("Korábbi időszak"), _aktualis = Ui.Valaszto("Aktuális időszak"),
        _valtozas = Ui.Valaszto("Változástípus", Ui.Enumok<TetelValtozas>());
    private readonly CheckBox _csak = new() { Content = "Csak változások", IsChecked = true };
    private readonly DataGrid _tabla = Ui.Tabla(("Azonosító", "EszkozId"), ("Eszköz", "Megnevezes"), ("Korábbi állapot", "KorabbiAllapot"),
        ("Aktuális állapot", "AktualisAllapot"), ("Korábban beolvasva", "KorabbiBeolvasott"), ("Most beolvasva", "AktualisBeolvasott"), ("Változás", "Valtozas"));
    private readonly TextBlock _osszeg = Ui.Szoveg();
    private readonly Lapozas _lap;
    private long? _aktivId;
    private OsszevetesSzuro _szuro = new();
    public OsszevetesOldal(ApiKliens api, Munkamenet session) : base(api, session)
    {
        _lap = new(() => Futtat(Lista));
        Eszkoztar.Children.Add(Ui.Mezo("Korábbi időszak", _korabbi)); Eszkoztar.Children.Add(Ui.Mezo("Aktuális időszak", _aktualis));
        Eszkoztar.Children.Add(Ui.Mezo("Változás", _valtozas)); Eszkoztar.Children.Add(_csak);
        Eszkoztar.Children.Add(Muvelet("Összevetés", Alkalmaz)); Eszkoztar.Children.Add(Muvelet("Időszakok frissítése", Frissites));
        DockPanel.SetDock(_osszeg, Dock.Top); Kozep.Children.Add(_osszeg);
        DockPanel.SetDock(_lap.Nezet, Dock.Bottom); Kozep.Children.Add(_lap.Nezet); Kozep.Children.Add(Ui.Kartya(_tabla));
    }
    protected override async Task Frissites()
    {
        var k = Ui.Id(_korabbi); var a = Ui.Id(_aktualis);
        var lista = await Api.LeltarIdoszakokAsync(null);
        Ui.Feltolt(_aktualis, lista.Select(i => new Valasztek(i.Id, i.Megnevezes)), a);
        Ui.Feltolt(_korabbi, lista.Select(i => new Valasztek(i.Id, i.Megnevezes)), k ?? lista.Skip(1).FirstOrDefault()?.Id);
        if (lista.Count >= 2) await Alkalmaz(); else Jelzes("Az összevetéshez legalább két leltáridőszak szükséges.");
    }
    private Task Alkalmaz()
    {
        if (Ui.Id(_korabbi) is not { } korabbi || Ui.Id(_aktualis) is not { } akt || korabbi == akt)
            throw new ArgumentException("Válassz két különböző időszakot.");
        _aktivId = akt; _lap.Oldal = 1;
        _szuro = new() { KorabbiIdoszakId = korabbi, Valtozas = Ui.EnumErtek<TetelValtozas>(_valtozas), CsakValtozasok = _csak.IsChecked == true };
        return Lista();
    }
    private async Task Lista()
    {
        if (_aktivId is not { } id) return;
        var adat = await Api.AdatokAsync<IdoszakOsszevetes>(ApiUtvonalak.Osszevetes(id), _szuro with { Oldal = _lap.Oldal, OldalMeret = _lap.OldalMeret });
        _tabla.ItemsSource = adat.Tetelek.Elemek; _lap.Frissit(adat.Tetelek.Osszesen, adat.Tetelek.OldalakSzama);
        _osszeg.Text = string.Join(" · ", adat.Darabok.Select(k => $"{Ui.Nev(k.Key)}: {k.Value}"));
    }
}
