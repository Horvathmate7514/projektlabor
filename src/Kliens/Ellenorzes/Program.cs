using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Leltarkezelo.Client.Szolgaltatasok;
using Leltarkezelo.Client.ViewModels;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Auth;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Kozos.Leltar;

internal static class Program
{
    private static int _sikeres;
    [STAThread]
    private static int Main()
    {
        try { Ellenorzes().GetAwaiter().GetResult(); Console.WriteLine($"{_sikeres} sikeres frontendellenőrzés."); return 0; }
        catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
    }
    private static void Ellenoriz(bool feltetel, string nev)
    {
        if (!feltetel) throw new InvalidOperationException("Sikertelen: " + nev);
        _sikeres++; Console.WriteLine("OK: " + nev);
    }
    private static async Task Ellenorzes()
    {
        using var halo = new Halo();
        using var http = new HttpClient(halo) { BaseAddress = new("http://teszt/") };
        var api = new ApiKliens(http);
        api.TokenBeallitasa("pelda-token");
        await api.AdatokAsync<LapozottLista<OsszesitesTetel>>(ApiUtvonalak.Tetelek(3),
            new OsszesitesSzuro { Allapot = TetelAllapot.MasKorzetben, Oldal = 2, OldalMeret = 25 });
        Ellenoriz(halo.Ut!.AbsolutePath == "/api/leltaridoszakok/3/tetelek" && halo.Ut.Query.Contains("Allapot=MasKorzetben"), "Típusos leltárszűrő és enum szerializálása");
        Ellenoriz(!halo.Ut.Query.Contains("LeltarkorzetId") && halo.Ut.Query.Contains("Oldal=2"), "Üres szűrők elhagyása és lapozás");
        Ellenoriz(halo.Token == "Bearer pelda-token", "Hitelesítés minden új szerverhívásnál");
        await api.AdatokAsync<object>(ApiUtvonalak.EszkozPillanat(5), new { Idopont = new DateTime(2026, 11, 30, 12, 0, 0, DateTimeKind.Utc) });
        Ellenoriz(Uri.UnescapeDataString(halo.Ut!.Query).Contains("2026-11-30T12:00:00.0000000Z"), "Korábbi időpont időzónával kerül a kérésbe");
        await api.AdatokAsync<object>(ApiUtvonalak.AuditNaplo, new { Entitas = "Állapot & hely" });
        Ellenoriz(halo.Ut!.Query.Contains("%26") && Uri.UnescapeDataString(halo.Ut.Query).Contains("Állapot & hely"), "Ékezetes szűrők és speciális karakterek URL-kódolása");
        await api.EszkozokAsync(new() { LeltarIdoszakId = 3, KodTipusId = 2, Megszunt = false, ErtekTol = 12500.5m,
            BeszerzesTol = new DateOnly(2020, 1, 2), Rendezes = "ertek", Csokkeno = true });
        Ellenoriz(halo.Ut!.Query.Contains("leltarIdoszakId=3") && halo.Ut.Query.Contains("kodTipusId=2") && halo.Ut.Query.Contains("megszunt=false"), "Bővített eszközszűrők továbbítása");
        Ellenoriz(halo.Ut.Query.Contains("ertekTol=12500.5") && halo.Ut.Query.Contains("beszerzesTol=2020-01-02") && halo.Ut.Query.Contains("csokkeno=true"), "Kultúrafüggetlen pénz, dátum és rendezés");
        await api.MentesAsync<EszkozReszletek>(ApiUtvonalak.Eszkoz(5),
            new EszkozAdatok("Próba", 1, null, 2, "db", 1500m, new DateOnly(2020, 1, 1), null, [new(1, "SAP-5")], "AQID"), true);
        using (var json = JsonDocument.Parse(halo.Torzs!))
            Ellenoriz(halo.Mod == HttpMethod.Put && json.RootElement.GetProperty("verzio").GetString() == "AQID"
                && json.RootElement.GetProperty("kodok").GetArrayLength() == 1, "Eszközmentés PUT-tal, verzióval és a teljes kódlistával");
        await api.MentesAsync<LeltarIdoszakAdat>(ApiUtvonalak.Nyitas(3), new { });
        Ellenoriz(halo.Mod == HttpMethod.Post && halo.Ut!.AbsolutePath.EndsWith("/3/nyitas"), "Állapotművelet POST-tal");
        var fajl = await api.FajlAsync(ApiUtvonalak.Jegyzokonyv(1));
        Ellenoriz(System.Text.Encoding.ASCII.GetString(fajl).StartsWith("%PDF"), "Bináris letöltés változtatás nélkül");
        halo.Statusz = HttpStatusCode.Conflict;
        try { await api.MentesAsync<object>(ApiUtvonalak.Eszkoz(5), new { }, true); throw new Exception("Nem érkezett hiba."); }
        catch (ApiHiba ex) { Ellenoriz(ex.Statusz == HttpStatusCode.Conflict && ex.Message == "Közben más módosította.", "409-es mentési hiba megjeleníthető üzenettel"); }
        var lejart = false; api.MunkamenetLejart += (_, _) => lejart = true;
        halo.Statusz = HttpStatusCode.Unauthorized;
        try { await api.AdatokAsync<object>(ApiUtvonalak.AuditNaplo); } catch (ApiHiba) { }
        Ellenoriz(lejart, "Lejárt munkamenet kezelése az új végpontoknál is");
        halo.Statusz = HttpStatusCode.OK;
        var session = new Munkamenet(api);
        session.Belepes(new("token", DateTime.UtcNow.AddHours(1), new(1, "teszt", "Teszt", [Szerepkorok.Megtekinto])));
        Ellenoriz(!session.Leltarozhat && !session.Importalhat, "Megtekintő módosító és leolvasási jogosultság nélkül");
        session.Belepes(new("token", DateTime.UtcNow.AddHours(1), new(1, "teszt", "Teszt", [Szerepkorok.Leltarozo])));
        Ellenoriz(session.Leltarozhat && !session.Importalhat, "Leltározó nem kap adminisztrációs műveleteket");
        session.Belepes(new("token", DateTime.UtcNow.AddHours(1), new(1, "teszt", "Teszt", [Szerepkorok.Leltarfelelos])));
        Ellenoriz(session.Leltarozhat && session.Importalhat, "Leltárfelelős kezelési jogosultságai");
        var oldal = new ProbaOldal();
        var elso = new TaskCompletionSource(); var masodik = new TaskCompletionSource();
        var a = oldal.Futtat(() => elso.Task); var b = oldal.Futtat(() => masodik.Task);
        elso.SetResult(); await a;
        Ellenoriz(oldal.Foglalt, "Párhuzamos betöltések alatt megmarad a foglaltság");
        masodik.SetResult(); await b;
        Ellenoriz(!oldal.Foglalt, "Az utolsó betöltés után feloldódik a felület");
    }
    private sealed class ProbaOldal : OldalViewModel
    {
        public override string Cim => "Próba";
        public Task Futtat(Func<Task> muvelet) => FuttatasAsync(muvelet);
    }
    private sealed class Halo : HttpMessageHandler
    {
        public Uri? Ut; public HttpMethod? Mod; public string? Torzs, Token;
        public HttpStatusCode Statusz = HttpStatusCode.OK;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct)
        {
            Ut = req.RequestUri; Mod = req.Method; Token = req.Headers.Authorization?.ToString();
            Torzs = req.Content is null ? null : await req.Content.ReadAsStringAsync(ct);
            if (Statusz != HttpStatusCode.OK) return new(Statusz) { Content = JsonContent.Create(new { detail = "Közben más módosította." }) };
            if (Ut!.AbsolutePath.EndsWith(".pdf")) return new(Statusz) { Content = new ByteArrayContent(System.Text.Encoding.ASCII.GetBytes("%PDF-test")) };
            object tartalom = Ut.AbsolutePath switch
            {
                "/api/eszkozok" => new LapozottLista<EszkozListaElem>([], 1, 50, 0),
                "/api/leltaridoszakok/3/tetelek" => new LapozottLista<OsszesitesTetel>([], 2, 25, 0),
                "/api/eszkozok/5" => new EszkozReszletek(5, "Próba", null, "A", "A", "Aktív", 2, "db", null, null, null, [], "AQID"),
                "/api/leltaridoszakok/3/nyitas" => new LeltarIdoszakAdat(3, "Próba", LeltarIdoszakTipus.Eves, new(2026, 1, 1), null, LeltarIdoszakStatusz.Nyitott, null, 2),
                _ => new { },
            };
            return new(Statusz) { Content = JsonContent.Create(tartalom, tartalom.GetType()) };
        }
    }
}
