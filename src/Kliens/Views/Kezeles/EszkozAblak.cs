using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using Leltarkezelo.Client.Szolgaltatasok;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Kozos.Leltar;

namespace Leltarkezelo.Client.Views.Kezeles;

public static class EszkozValaszto
{
    public static Task<long?> Valaszt(ApiKliens api)
    {
        var ablak = new UrlapAblak("Eszköz kiválasztása");
        var keres = Ui.Bevitel("Eszköz keresése");
        var tabla = Ui.Tabla(("Azonosító", "Id"), ("Eszköz", "Megnevezes"), ("Kódok", "Kodok"), ("Körzet", "LeltarkorzetKod"));
        tabla.Height = 370;
        Lapozas? lap = null;
        async Task Betolt()
        {
            var adat = await api.EszkozokAsync(new() { Kereses = keres.Text, Oldal = lap!.Oldal, OldalMeret = lap.OldalMeret });
            tabla.ItemsSource = adat.Elemek; lap.Frissit(adat.Osszesen, adat.OldalakSzama);
        }
        lap = new(() => ablak.Futtat(Betolt));
        ablak.Mezok.Children.Add(Ui.Mezo("Kód vagy megnevezés", keres));
        ablak.Mezok.Children.Add(Ui.Gomb("Keresés", () => ablak.Futtat(async () => { lap.Oldal = 1; await Betolt(); })));
        ablak.Mezok.Children.Add(tabla); ablak.Mezok.Children.Add(lap.Nezet);
        long? eredmeny = null;
        ablak.Mentes = () =>
        {
            eredmeny = (tabla.SelectedItem as EszkozListaElem)?.Id ?? throw new ArgumentException("Válassz egy eszközt a listából.");
            return Task.CompletedTask;
        };
        ablak.Betoltes = Betolt;
        ablak.ShowDialog(); return Task.FromResult(ablak.Sikeres ? eredmeny : null);
    }
}

public sealed class EszkozSzerkeszto : UrlapAblak
{
    public long? MentettId { get; private set; }
    public EszkozSzerkeszto(ApiKliens api, long? id = null) : base(id is null ? "Új eszköz" : "Eszköz alapadatainak szerkesztése")
    {
        Betoltes = async () =>
        {
            var korzetek = await api.LeltarkorzetekAsync();
            var tipusok = await api.EszkozTipusokAsync(); var kodtipusok = await api.AdatokAsync<List<LeltarKezelo.Kozos.Torzsadatok.KodTipusAdat>>(ApiUtvonalak.KodTipusok);
            var regi = id is { } az ? await api.EszkozAsync(az) : null;
            var hozz = id is { } ez ? await api.AdatokAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozHozzarendelesek(ez)) : null;
            var nev = Ui.Bevitel("Eszköz megnevezése", regi?.Megnevezes, EszkozAdatok.MaxMegnevezesHossz);
            var korzet = Ui.Valaszto("Eszköz körzete");
            Ui.Feltolt(korzet, korzetek.Select(k => new Valasztek(k.Id, $"{k.Kod} – {k.Nev}")), korzetek.FirstOrDefault(k => k.Kod == regi?.LeltarkorzetKod)?.Id);
            if (regi is not null && korzetek.All(k => k.Kod != regi.LeltarkorzetKod)) korzet.SelectedIndex = -1;
            var tipus = Ui.Valaszto("Eszköztípus");
            var tipusLista = new[] { new Valasztek(null, "Nincs típus") }.Concat(tipusok.Select(t => new Valasztek(t.Id, t.Nev))).ToList();
            if (hozz?.EszkozTipusId is { } aktualisTipus && tipusok.All(t => t.Id != aktualisTipus))
                tipusLista.Add(new(aktualisTipus, $"{hozz.EszkozTipus} (jelenlegi)"));
            Ui.Feltolt(tipus, tipusLista, hozz?.EszkozTipusId);
            var menny = Ui.Bevitel("Elvárt mennyiség", (regi?.ElvartMennyiseg ?? 1).ToString());
            var egyseg = Ui.Bevitel("Mennyiségi egység", regi?.MennyisegiEgyseg, 20);
            var ertek = Ui.Bevitel("Eszköz értéke", regi?.Ertek?.ToString(CultureInfo.CurrentCulture));
            var datum = Ui.Datum("Beszerzés dátuma", regi?.BeszerzesDatuma?.ToDateTime(TimeOnly.MinValue));
            var megj = Ui.Bevitel("Megjegyzés", regi?.Megjegyzes); megj.AcceptsReturn = true; megj.MinHeight = 65;
            Mezok.Children.Clear();
            Mezok.Children.Add(Ui.Mezo("Megnevezés *", nev));
            var fo = new WrapPanel(); fo.Children.Add(Ui.Mezo("Körzet *", korzet)); fo.Children.Add(Ui.Mezo("Típus", tipus));
            fo.Children.Add(Ui.Mezo("Elvárt mennyiség *", menny)); fo.Children.Add(Ui.Mezo("Mennyiségi egység", egyseg));
            fo.Children.Add(Ui.Mezo("Érték (Ft)", ertek)); fo.Children.Add(Ui.Mezo("Beszerzés dátuma", datum)); Mezok.Children.Add(fo);
            Mezok.Children.Add(Ui.Mezo("Megjegyzés", megj));
            Mezok.Children.Add(Ui.Szoveg("Azonosító kódok – legalább egy kötelező. Az eltávolított kód inaktívvá válik, az előzménye megmarad."));
            var kodPanel = new StackPanel(); var kodSorok = new List<(WrapPanel Sor, ComboBox Tipus, TextBox Ertek)>();
            void KodSor(long? tipusId = null, string? szoveg = null)
            {
                var sor = new WrapPanel(); var kt = Ui.Valaszto("Kódtípus");
                Ui.Feltolt(kt, kodtipusok.Select(t => new Valasztek(t.Id, t.Nev)), tipusId);
                var er = Ui.Bevitel("Azonosító kód", szoveg, EszkozAdatok.MaxKodHossz); er.Width = 280;
                sor.Children.Add(kt); sor.Children.Add(er);
                sor.Children.Add(Ui.Gomb("Kód eltávolítása", () => { kodPanel.Children.Remove(sor); kodSorok.RemoveAll(k => k.Sor == sor); return Task.CompletedTask; }));
                kodSorok.Add((sor, kt, er)); kodPanel.Children.Add(sor);
            }
            foreach (var k in regi?.Kodok.Where(k => k.Aktiv) ?? [])
            {
                var kt = kodtipusok.FirstOrDefault(t => t.Nev == k.KodTipus)
                    ?? throw new ArgumentException($"A(z) {k.KodTipus} jelenlegi kódtípusa nem választható. Az adatokat nem módosítottuk.");
                KodSor(kt.Id, k.Ertek);
            }
            if (kodSorok.Count == 0) KodSor();
            Mezok.Children.Add(kodPanel); Mezok.Children.Add(Ui.Gomb("Új kód", () => { KodSor(); return Task.CompletedTask; }));
            Mentes = async () =>
            {
                if (string.IsNullOrWhiteSpace(nev.Text) || Ui.Id(korzet) is not { } korzetId)
                    throw new ArgumentException("A megnevezés és a körzet kötelező.");
                if (kodSorok.Count == 0 || kodSorok.Any(k => Ui.Id(k.Tipus) is null || string.IsNullOrWhiteSpace(k.Ertek.Text)))
                    throw new ArgumentException("Legalább egy kitöltött, típushoz rendelt kód kötelező.");
                var adat = new EszkozAdatok(nev.Text.Trim(), korzetId, Ui.Id(tipus), Ui.Pozitiv(menny.Text, "Mennyiség"),
                    egyseg.Text, Ui.Penz(ertek), Ui.Nap(datum), megj.Text,
                    kodSorok.Select(k => new EszkozKodBevitel(Ui.Id(k.Tipus)!.Value, k.Ertek.Text.Trim())).ToList(), regi?.Verzio);
                var valasz = await api.MentesAsync<EszkozReszletek>(id is { } letezo ? ApiUtvonalak.Eszkoz(letezo) : ApiUtvonalak.Eszkozok, adat, id is not null);
                MentettId = valasz.Id;
            };
        };
    }
}

public static class EszkozAblak
{
    private static TabItem Ful(string cim, object tartalom) => new() { Header = cim, Content = tartalom, Padding = new(8) };
    private static DataGrid TortenetTabla(System.Collections.IEnumerable lista, params (string, string)[] oszlopok)
    { var t = Ui.Tabla(oszlopok); t.ItemsSource = lista; t.Height = 380; return t; }

    public static Task Megnyit(ApiKliens api, Munkamenet session, long id)
    {
        var ablak = new UrlapAblak("Eszközadatlap és előzmények", false) { Width = 1080, Height = 780 };
        async Task Betolt()
        {
            var e = await api.EszkozAsync(id);
            var h = await api.AdatokAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozHozzarendelesek(id));
            var tortenet = await api.AdatokAsync<EszkozTortenet>(ApiUtvonalak.EszkozTortenet(id));
            var kiegeszitok = await api.AdatokAsync<List<KiegeszitoAdat>>(ApiUtvonalak.EszkozKiegeszitoi(id), new { Lezartakkal = true });
            ablak.Title = $"Eszköz: {e.Megnevezes}"; ablak.Mezok.Children.Clear();
            var tabs = new TabControl(); ablak.Mezok.Children.Add(tabs);
            var alap = new StackPanel();
            alap.Children.Add(Ui.Szoveg($"{e.Megnevezes}\n{e.LeltarkorzetKod} – {e.LeltarkorzetNev}\nÁllapot: {h.Allapot}\nHely: {h.Helyiseg ?? "Ismeretlen"}\nFelelős: {h.Felelos ?? "Nincs"}\nTípus: {h.EszkozTipus ?? "Nincs"}\nElvárt mennyiség: {e.ElvartMennyiseg} {e.MennyisegiEgyseg}\nÉrték: {e.Ertek:N2} Ft\nBeszerzés: {e.BeszerzesDatuma:yyyy.MM.dd.}\n{e.Megjegyzes}"));
            alap.Children.Add(TortenetTabla(e.Kodok, ("Kódtípus", "KodTipus"), ("Érték", "Ertek"), ("Aktív", "Aktiv")));
            if (session.Importalhat)
                alap.Children.Add(Ui.Gomb("Alapadatok és kódok szerkesztése", () => ablak.Futtat(async () =>
                { var edit = new EszkozSzerkeszto(api, id); if (edit.ShowDialog() == true) await Betolt(); })));
            tabs.Items.Add(Ful("Adatlap", alap));

            if (session.Importalhat)
            {
                var szerk = new StackPanel();
                var hely = Ui.Valaszto("Új helyiség", new[] { new Valasztek(null, "Ismeretlen hely") }.Concat((await api.HelyisegekAsync()).Select(t => new Valasztek(t.Id, $"{t.Epulet} {t.Szobaszam} – {t.Megnevezes}")))); hely.SelectedValue = h.HelyisegId;
                var felelos = Ui.Valaszto("Új felelős", new[] { new Valasztek(null, "Nincs felelős") }.Concat((await api.FelelosokAsync()).Select(t => new Valasztek(t.Id, t.Nev)))); felelos.SelectedValue = h.FelelosId;
                var tipus = Ui.Valaszto("Új típus", new[] { new Valasztek(null, "Nincs típus") }.Concat((await api.EszkozTipusokAsync()).Select(t => new Valasztek(t.Id, t.Nev)))); tipus.SelectedValue = h.EszkozTipusId;
                void Jelenlegi(ComboBox mezo, long? jelenlegi, string? nev)
                {
                    if (jelenlegi is not { } az || mezo.SelectedValue is not null) return;
                    var lista = ((IEnumerable<Valasztek>)mezo.ItemsSource).Append(new(az, $"{nev} (jelenlegi)"));
                    Ui.Feltolt(mezo, lista, az);
                }
                Jelenlegi(hely, h.HelyisegId, h.Helyiseg); Jelenlegi(felelos, h.FelelosId, h.Felelos); Jelenlegi(tipus, h.EszkozTipusId, h.EszkozTipus);
                void Hozzarendeles(string cim, ComboBox valaszto, string gomb, Func<Task> mentes)
                {
                    valaszto.Width = 350;
                    var sor = new WrapPanel(); sor.Children.Add(Ui.Mezo(cim, valaszto));
                    sor.Children.Add(Ui.Gomb(gomb, () => ablak.Futtat(mentes))); szerk.Children.Add(sor);
                }
                Hozzarendeles("Helyiség", hely, "Áthelyezés mentése", async () =>
                { await api.MentesAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozHely(id), new HelyKeres(Ui.Id(hely)), true); await Betolt(); });
                Hozzarendeles("Felelős", felelos, "Felelős mentése", async () =>
                { await api.MentesAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozFelelos(id), new FelelosKeres(Ui.Id(felelos)), true); await Betolt(); });
                Hozzarendeles("Típus", tipus, "Típus mentése", async () =>
                { await api.MentesAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozTipusa(id), new TipusKeres(Ui.Id(tipus)), true); await Betolt(); });
                var allapot = Ui.Valaszto("Új állapot", (await api.EszkozAllapotokAsync()).Select(a => new Valasztek(a.Id, a.Nev))); allapot.SelectedValue = h.EszkozAllapotId;
                var indok = Ui.Bevitel("Állapotváltás indoka", hossz: AllapotKeres.MaxIndoklasHossz);
                var ugyirat = Ui.Bevitel("Ügyiratszám", hossz: AllapotKeres.MaxUgyiratszamHossz);
                var allapotSor = new WrapPanel(); allapotSor.Children.Add(Ui.Mezo("Új állapot", allapot));
                indok.Width = 350; allapotSor.Children.Add(Ui.Mezo("Indoklás *", indok)); allapotSor.Children.Add(Ui.Mezo("Ügyiratszám", ugyirat)); szerk.Children.Add(allapotSor);
                szerk.Children.Add(Ui.Gomb("Állapotváltás mentése", () => ablak.Futtat(async () =>
                {
                    if (Ui.Id(allapot) is not { } allapotId || string.IsNullOrWhiteSpace(indok.Text)) throw new ArgumentException("Válassz állapotot, és add meg az indoklást.");
                    if (!Ui.Megerosit("Állapotváltás", $"Módosítod az eszköz állapotát erre: {allapot.Text}?\nMegszűnéskor a szerver lezárhatja a hozzárendeléseket.")) return;
                    await api.MentesAsync<EszkozHozzarendelesek>(ApiUtvonalak.EszkozAllapot(id), new AllapotKeres(allapotId, indok.Text.Trim(), ugyirat.Text)); await Betolt();
                })));
                tabs.Items.Add(Ful("Hozzárendelések / állapot", szerk));
            }
            var tort = new TabControl();
            tort.Items.Add(Ful("Állapotok", TortenetTabla(tortenet.Allapotok, ("Időpont", "Idopont"), ("Régi állapot", "RegiAllapot"), ("Új állapot", "UjAllapot"), ("Indoklás", "Indoklas"), ("Ügyirat", "Ugyiratszam"), ("Rögzítette", "Felhasznalo"))));
            tort.Items.Add(Ful("Helyek", TortenetTabla(tortenet.Helyek, ("Helyiség", "Helyiseg"), ("Ettől", "ErvenyesTol"), ("Eddig", "ErvenyesIg"), ("Forrás", "Forras"), ("Rögzítette", "Rogzitette"))));
            tort.Items.Add(Ful("Felelősök", TortenetTabla(tortenet.Felelosok, ("Felelős", "Nev"), ("Ettől", "ErvenyesTol"), ("Eddig", "ErvenyesIg"), ("Rögzítette", "Rogzitette"))));
            var leltarGrid = TortenetTabla(tortenet.Leltarak, ("Időszak", "Megnevezes"), ("Állapot", "Statusz"), ("Eredmény", "Allapot"), ("Elvárt", "ElvartMennyiseg"), ("Beolvasott", "BeolvasottMennyiseg"), ("Talált körzetek", "TalaltKorzetek"));
            var leltarPanel = new StackPanel(); leltarPanel.Children.Add(leltarGrid);
            var helyReszlet = Ui.Tabla(("Leltárban rögzített hely", "Helyiseg"), ("Mennyiség", "Mennyiseg")); helyReszlet.Height = 130; leltarPanel.Children.Add(helyReszlet);
            leltarGrid.Height = 250;
            leltarGrid.SelectionChanged += (_, _) => helyReszlet.ItemsSource = (leltarGrid.SelectedItem as LeltarTortenetElem)?.Helyisegek;
            tort.Items.Add(Ful("Leltárak", leltarPanel));
            tort.Items.Add(Ful("Adatmódosítások", TortenetTabla(tortenet.Modositasok.Select(a => new AuditSor(a)), ("Időpont", "Idopont"), ("Művelet", "Muvelet"), ("Felhasználó", "Felhasznalo"), ("Régi értékek", "Regi"), ("Új értékek", "Uj"))));
            tabs.Items.Add(Ful("Történet", tort));
            var pillanat = new StackPanel(); var nap = Ui.Datum("Korábbi dátum", DateTime.Today); var ora = Ui.Bevitel("Korábbi időpont", "12:00:00");
            var pillSzoveg = Ui.Szoveg(); pillanat.Children.Add(Ui.Mezo("Dátum", nap)); pillanat.Children.Add(Ui.Mezo("Idő (óó:pp:mm)", ora));
            pillanat.Children.Add(Ui.Gomb("Korábbi állapot lekérdezése", () => ablak.Futtat(async () =>
            {
                if (nap.SelectedDate is not { } n || !TimeSpan.TryParseExact(ora.Text, new[] { @"hh\:mm", @"hh\:mm\:ss" }, CultureInfo.InvariantCulture, out var o))
                    throw new ArgumentException("Adj meg érvényes dátumot és időt (óó:pp vagy óó:pp:mm).");
                var p = await api.AdatokAsync<EszkozPillanat>(ApiUtvonalak.EszkozPillanat(id), new { Idopont = DateTime.SpecifyKind(n.Date.Add(o), DateTimeKind.Local).ToUniversalTime() });
                pillSzoveg.Text = !p.Letezett ? "Az eszköz a kiválasztott időpontban még nem létezett a rendszerben." : $"Állapot: {p.Allapot}\nMegszűnt: {(p.Megszunt ? "Igen" : "Nem")}\nHely: {p.Helyiseg ?? "Ismeretlen"}\nFelelős: {p.Felelos ?? "Nincs"}";
            }))); pillanat.Children.Add(pillSzoveg); tabs.Items.Add(Ful("Korábbi időpont", pillanat));
            var kiegPanel = new StackPanel();
            var kieg = TortenetTabla(kiegeszitok, ("Megnevezés", "Megnevezes"), ("Mennyiség", "Mennyiseg"), ("Kapcsolva ettől", "ErvenyesTol"), ("Lezárva", "ErvenyesIg"));
            kiegPanel.Children.Add(kieg);
            if (session.Importalhat)
            {
                kiegPanel.Children.Add(Ui.Gomb("Új kiegészítő", () => ablak.Futtat(async () => { await UjKiegeszito(api, id); await Betolt(); })));
                kiegPanel.Children.Add(Ui.Gomb("Kiegészítő kapcsolatának lezárása", () => ablak.Futtat(async () =>
                {
                    if (kieg.SelectedItem is not KiegeszitoAdat k || k.ErvenyesIg is not null) throw new ArgumentException("Válassz aktív kiegészítőkapcsolatot.");
                    if (!Ui.Megerosit("Kapcsolat lezárása", $"Lezárod ezt a kapcsolatot: {k.Megnevezes}? Az eszköz megmarad.")) return;
                    await api.MentesAsync<KiegeszitoAdat>(ApiUtvonalak.KiegeszitoLezaras(k.Id), new { }); await Betolt();
                })));
            }
            tabs.Items.Add(Ful("Kiegészítők", kiegPanel));
            ablak.Mezok.Children.Add(Ui.Gomb("Adatlap frissítése", () => ablak.Futtat(Betolt)));
        }
        ablak.Betoltes = Betolt; ablak.ShowDialog(); return Task.CompletedTask;
    }

    private static Task UjKiegeszito(ApiKliens api, long foId)
    {
        var ablak = new UrlapAblak("Kiegészítő hozzárendelése");
        long? kiegId = null; var kivalasztott = Ui.Szoveg("Leírt tartozék; önálló eszköz nincs kiválasztva.");
        ablak.Mezok.Children.Add(kivalasztott);
        ablak.Mezok.Children.Add(Ui.Gomb("Nyilvántartott eszköz kiválasztása", () => ablak.Futtat(async () =>
        { var valasztott = await EszkozValaszto.Valaszt(api); if (valasztott is { } id) { kiegId = id; kivalasztott.Text = (await api.EszkozAsync(id)).Megnevezes; } })));
        ablak.Mezok.Children.Add(Ui.Gomb("Csak leírt tartozék", () => { kiegId = null; kivalasztott.Text = "Leírt tartozék"; return Task.CompletedTask; }));
        var leiras = Ui.Bevitel("Tartozék leírása", hossz: KiegeszitoFelvetel.MaxLeirasHossz); var menny = Ui.Bevitel("Tartozék mennyisége", "1");
        ablak.Mezok.Children.Add(Ui.Mezo("Leírás (önálló eszköz nélkül kötelező)", leiras)); ablak.Mezok.Children.Add(Ui.Mezo("Mennyiség", menny));
        ablak.Mentes = async () =>
        {
            if (kiegId is null && string.IsNullOrWhiteSpace(leiras.Text)) throw new ArgumentException("Válassz eszközt, vagy add meg a tartozék leírását.");
            await api.MentesAsync<KiegeszitoAdat>(ApiUtvonalak.EszkozKiegeszitoi(foId), new KiegeszitoFelvetel(kiegId, leiras.Text, Ui.Pozitiv(menny.Text, "Mennyiség")));
        };
        ablak.ShowDialog(); return Task.CompletedTask;
    }

    public static Task LeolvasasKiegeszitok(ApiKliens api, Munkamenet session, long leolvasasId)
    {
        var ablak = new UrlapAblak("Leolvasáshoz tartozó kiegészítők", false);
        var tabla = Ui.Tabla(("Megnevezés", "Megnevezes"), ("Mennyiség", "Mennyiseg"), ("Ellenőrzés", "Ellenorzes"), ("Önálló eszköz", "KiegeszitoEszkozId")); tabla.Height = 380;
        ablak.Mezok.Children.Add(Ui.Szoveg("Saját kóddal rendelkező kiegészítőt külön beolvasással ellenőrizz. A kód nélküli tartozék közvetlen ellenőrzése itt megerősíthető vagy visszavonható."));
        ablak.Mezok.Children.Add(tabla);
        async Task Betolt() => tabla.ItemsSource = await api.AdatokAsync<List<KiegeszitoAdat>>(ApiUtvonalak.LeolvasasKiegeszitoi(leolvasasId));
        async Task Ellenoriz(bool kozvetlen)
        {
            if (tabla.SelectedItem is not KiegeszitoAdat k || k.KiegeszitoEszkozId is not null) throw new ArgumentException("Válassz saját kód nélküli tartozékot.");
            tabla.ItemsSource = await api.MentesAsync<List<KiegeszitoAdat>>(ApiUtvonalak.LeolvasasKiegeszitoje(leolvasasId, k.Id), new KiegeszitoEllenorzesKeres(kozvetlen), true);
        }
        if (session.Leltarozhat)
        {
            ablak.Mezok.Children.Add(Ui.Gomb("Közvetlenül ellenőriztem", () => ablak.Futtat(() => Ellenoriz(true))));
            ablak.Mezok.Children.Add(Ui.Gomb("Csak feltételezetten van meg", () => ablak.Futtat(() => Ellenoriz(false))));
        }
        ablak.Betoltes = Betolt; ablak.ShowDialog(); return Task.CompletedTask;
    }
}
