using System.Security.Claims;
using LeltarKezelo.Kozos.Leltar;
using LeltarKezelo.Szerver.Adat;
using LeltarKezelo.Szerver.Adat.Entitasok;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LeltarKezelo.Szerver.Szolgaltatasok;

/// <summary>
/// Leltárjegyzőkönyv PDF-ben egy lezárt leltáridőszakról (kiegészítő funkció B, 12. alkalom, D-050).
/// Csak lezárt időszakról készül, így a tartalma már nem változhat; minden generálás egyedi azonosítót kap és naplózódik.
/// </summary>
public class JegyzokonyvSzolgaltatas(
    LeltarDbContext db, OsszesitesSzolgaltatas osszesites, LeltarIdoszakSzolgaltatas idoszakok, TimeProvider ido)
{
    public const string NaploEntitas = "LeltarJegyzokonyv";
    public const string NaploMuvelet = "GENERALAS";

    static JegyzokonyvSzolgaltatas() => QuestPDF.Settings.License = LicenseType.Community;

    public async Task<(byte[] Tartalom, string Azonosito)> KeszitesAsync(long idoszakId, ClaimsPrincipal felhasznalo, CancellationToken ct)
    {
        var idoszak = await idoszakok.ReszletekAsync(idoszakId, ct)
            ?? throw UzletiHiba.NemTalalhato($"Nincs {idoszakId} azonosítójú leltáridőszak.");
        if (idoszak.Statusz != LeltarIdoszakStatusz.Lezart)
            throw UzletiHiba.Utkozes("Jegyzőkönyv csak lezárt leltáridőszakról készíthető.");

        var korzetek = await osszesites.KorzetekAsync(idoszakId, felhasznalo, ct);
        var elteresek = await osszesites.SzurtTetelekAsync(idoszakId, new OsszesitesSzuro { CsakElteresek = true }, felhasznalo, ct);
        var resztvevok = await db.Leolvasasok.AsNoTracking()
            .Where(l => l.LeltarIdoszakId == idoszakId && !l.Sztornozva)
            .Select(l => l.Felhasznalo.Nev).Distinct().OrderBy(n => n).ToListAsync(ct);

        var most = Idopontok.Ezredre(ido.GetUtcNow().UtcDateTime);
        var azonosito = $"LJ-{idoszakId}-{most:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var tartalom = Pdf(idoszak, korzetek, elteresek, resztvevok, azonosito, most, felhasznalo.Identity?.Name ?? "");

        db.AuditNaplo.Add(new AuditNaplo
        {
            Entitas = NaploEntitas,
            EntitasId = idoszakId,
            Muvelet = NaploMuvelet,
            UjErtekJson = $"{{\"Azonosito\":\"{azonosito}\",\"Elteresek\":{elteresek.Count}}}",
            FelhasznaloId = felhasznalo.FelhasznaloId(),
            Idopont = most,
        });
        await db.SaveChangesAsync(ct);
        return (tartalom, azonosito);
    }

    private static byte[] Pdf(
        LeltarIdoszakAdat idoszak, IReadOnlyList<KorzetOsszesites> korzetek, IReadOnlyList<OsszesitesTetel> elteresek,
        IReadOnlyList<string> resztvevok, string azonosito, DateTime most, string keszito) =>
        Document.Create(doc => doc.Page(oldal =>
        {
            oldal.Size(PageSizes.A4);
            oldal.Margin(18, Unit.Millimetre);
            oldal.DefaultTextStyle(t => t.FontSize(9));

            oldal.Header().Column(c =>
            {
                c.Item().Text("LELTÁRJEGYZŐKÖNYV").FontSize(16).Bold();
                c.Item().Text($"{idoszak.Megnevezes} · {idoszak.Kezdete:yyyy.MM.dd.} – {idoszak.Vege:yyyy.MM.dd.} · lezárva: {idoszak.Lezarva:yyyy.MM.dd. HH:mm} (UTC)");
                c.Item().Text($"Azonosító: {azonosito} · Készült: {most:yyyy.MM.dd. HH:mm} (UTC) · Készítette: {keszito}").FontSize(8);
            });

            oldal.Content().PaddingTop(8).Column(c =>
            {
                c.Spacing(8);
                c.Item().Text($"Résztvevők: {(resztvevok.Count == 0 ? "–" : string.Join(", ", resztvevok))}");

                c.Item().Text("1. Összesítés körzetenként").Bold().FontSize(11);
                c.Item().Table(t =>
                {
                    t.ColumnsDefinition(o => { o.RelativeColumn(3); for (var i = 0; i < 6; i++) o.RelativeColumn(); });
                    Fejlec(t, "Körzet", "Elvárt", "Rendben", "Hiányzik", "Többlet", "Más körzetben", "Ide került");
                    foreach (var k in korzetek)
                        Sor(t, $"{k.Kod} – {k.Nev}", k.ElvartTetelek, k.Rendben, k.Hianyzik, k.Tobblet, k.MasKorzetben, k.MasKorzetbolIdeKerult);
                    Sor(t, "Összesen", korzetek.Sum(k => k.ElvartTetelek), korzetek.Sum(k => k.Rendben), korzetek.Sum(k => k.Hianyzik),
                        korzetek.Sum(k => k.Tobblet), korzetek.Sum(k => k.MasKorzetben), korzetek.Sum(k => k.MasKorzetbolIdeKerult));
                });

                c.Item().Text($"2. Eltérések ({elteresek.Count} tétel)").Bold().FontSize(11);
                if (elteresek.Count == 0)
                    c.Item().Text("A leltár eltérés nélkül zárult.");
                else
                    c.Item().Table(t =>
                    {
                        t.ColumnsDefinition(o => { o.ConstantColumn(40); o.RelativeColumn(3); o.RelativeColumn(); for (var i = 0; i < 4; i++) o.RelativeColumn(); });
                        Fejlec(t, "Az.", "Megnevezés", "Körzet", "Elvárt", "Beolvasva", "Eltérés", "Állapot");
                        foreach (var e in elteresek)
                            Sor(t, e.EszkozId, e.Megnevezes, e.ElvartKorzetKod ?? "–", e.ElvartMennyiseg, e.BeolvasottMennyiseg,
                                e.Tobblet - e.Hiany, OsszesitesExcel.AllapotNev(e.Allapot));
                    });

                c.Item().PaddingTop(24).Row(r =>
                {
                    foreach (var szerep in new[] { "Leltárfelelős", "Leltározó", "Szervezeti egység vezetője" })
                        r.RelativeItem().PaddingHorizontal(8).Column(a =>
                        {
                            a.Item().PaddingTop(24).LineHorizontal(0.5f);
                            a.Item().AlignCenter().Text(szerep).FontSize(8);
                        });
                });
            });

            oldal.Footer().AlignCenter().Text(t =>
            {
                t.Span($"{azonosito} · ").FontSize(7);
                t.CurrentPageNumber().FontSize(7);
                t.Span(" / ").FontSize(7);
                t.TotalPages().FontSize(7);
            });
        })).GeneratePdf();

    private static void Fejlec(TableDescriptor t, params string[] cimek)
    {
        foreach (var cim in cimek)
            t.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(cim).Bold();
    }

    private static void Sor(TableDescriptor t, params object[] ertekek)
    {
        foreach (var ertek in ertekek)
            t.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten1).Padding(3).Text(ertek.ToString());
    }
}
