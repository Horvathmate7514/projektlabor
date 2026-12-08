using System.Security.Claims;
using System.Text.Json;
using LeltarKezelo.Kozos.Cimkek;
using LeltarKezelo.Kozos.Naplo;
using LeltarKezelo.Szerver.Adat;
using LeltarKezelo.Szerver.Adat.Entitasok;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using KodTipusok = LeltarKezelo.Szerver.Adat.KezdetiAdatok.KodTipusok;

namespace LeltarKezelo.Szerver.Szolgaltatasok;

/// <summary>
/// Eszköz- és helyiségcímkék PDF-ben, etikettívre (kiegészítő funkció B, 12. alkalom, D-055).
/// Ha egy eszköznek nincs vonalkódként nyomtatható kódja, új belső vonalkódot kap; a helyiség vonalkódja ugyanígy
/// pótlódik. Minden kinyomtatott címke naplózódik az eszköz (helyiség) audit naplójában.
/// </summary>
public class CimkeSzolgaltatas(LeltarDbContext db, TimeProvider ido)
{
    private const double A4Szelesseg = 210;
    private const double A4Magassag = 297;

    /// <summary>A nyomtatandó kód választási sorrendje: a fizikai leltárcímke száma az első.</summary>
    private static readonly long[] KodSorrend =
        [KodTipusok.LeltariSzam1, KodTipusok.SapSzam, KodTipusok.BelsoVonalkod, KodTipusok.LeltariSzam2, KodTipusok.GyartasiSzam];

    static CimkeSzolgaltatas() => QuestPDF.Settings.License = LicenseType.Community;

    private sealed record Cimke(string Kod, string Cim, string? Alcim, string? Megjegyzes);

    public async Task<byte[]> EszkozCimkekAsync(EszkozCimkeKeres keres, ClaimsPrincipal felhasznalo, CancellationToken ct)
    {
        var elrendezes = Ellenorzott(keres.Elrendezes);
        if (!Enum.IsDefined(keres.Formatum))
            throw UzletiHiba.Hibas("Ismeretlen kódformátum.");

        List<long> idk;
        if (keres.EszkozIdk is { Count: > 0 } kert)
        {
            idk = kert.Distinct().ToList();
            var leteznek = await db.Eszkozok.CountAsync(e => idk.Contains(e.Id), ct);
            if (leteznek != idk.Count)
                throw UzletiHiba.NemTalalhato("A kért eszközök közül nem mind létezik.");
        }
        else if (keres.HelyisegId is { } helyisegId)
        {
            if (!await db.Helyisegek.AnyAsync(h => h.Id == helyisegId, ct))
                throw UzletiHiba.NemTalalhato($"Nincs {helyisegId} azonosítójú helyiség.");
            idk = await db.Elhelyezesek
                .Where(h => h.HelyisegId == helyisegId && h.ErvenyesIg == null && !h.Eszkoz.EszkozAllapot.Megszunt)
                .OrderBy(h => h.Eszkoz.Megnevezes).ThenBy(h => h.EszkozId)
                .Select(h => h.EszkozId)
                .ToListAsync(ct);
            if (idk.Count == 0)
                throw UzletiHiba.Hibas("A helyiségben nincs élő eszköz, amelyre címke készülhetne.");
        }
        else
            throw UzletiHiba.Hibas("Add meg az eszközöket vagy a helyiséget.");
        if (idk.Count > EszkozCimkeKeres.MaxCimkek)
            throw UzletiHiba.Hibas($"Egyszerre legfeljebb {EszkozCimkeKeres.MaxCimkek} címke készülhet.");

        db.AktualisFelhasznaloId ??= felhasznalo.FelhasznaloId();
        var eszkozok = await db.Eszkozok.Include(e => e.Kodok).ThenInclude(k => k.KodTipus)
            .Where(e => idk.Contains(e.Id)).ToDictionaryAsync(e => e.Id, ct);
        var helyek = await db.Elhelyezesek.AsNoTracking()
            .Where(h => idk.Contains(h.EszkozId) && h.ErvenyesIg == null)
            .Select(h => new { h.EszkozId, Nev = h.Helyiseg.Epulet + " " + h.Helyiseg.Szobaszam })
            .ToDictionaryAsync(h => h.EszkozId, h => h.Nev, ct);

        var most = Idopontok.Ezredre(ido.GetUtcNow().UtcDateTime);
        var azonosito = $"CK-{most:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var cimkek = new List<Cimke>();
        foreach (var id in idk)
        {
            var e = eszkozok[id];
            var kod = NyomtathatoKod(e, keres.Formatum) ?? await UjBelsoKodAsync(e, ct);
            var leltari = e.Kodok.FirstOrDefault(k => k.Aktiv && k.KodTipusId == KodTipusok.LeltariSzam1)?.Ertek;
            cimkek.Add(new Cimke(kod, e.Megnevezes,
                leltari is not null && leltari != kod ? $"Leltári szám: {leltari}" : null,
                helyek.GetValueOrDefault(id)));
            db.AuditNaplo.Add(Naplosor(nameof(Eszkoz), id, kod, azonosito, most));
        }

        var pdf = Pdf(cimkek, keres.Formatum, elrendezes, azonosito);
        await db.SaveChangesAsync(ct);
        return pdf;
    }

    public async Task<byte[]> HelyisegCimkekAsync(HelyisegCimkeKeres keres, ClaimsPrincipal felhasznalo, CancellationToken ct)
    {
        var elrendezes = Ellenorzott(keres.Elrendezes);
        if (!Enum.IsDefined(keres.Formatum))
            throw UzletiHiba.Hibas("Ismeretlen kódformátum.");
        var idk = keres.HelyisegIdk?.Distinct().ToList() ?? [];
        if (idk.Count == 0)
            throw UzletiHiba.Hibas("Add meg a helyiségeket.");
        if (idk.Count > EszkozCimkeKeres.MaxCimkek)
            throw UzletiHiba.Hibas($"Egyszerre legfeljebb {EszkozCimkeKeres.MaxCimkek} címke készülhet.");

        db.AktualisFelhasznaloId ??= felhasznalo.FelhasznaloId();
        var helyisegek = await db.Helyisegek.Where(h => idk.Contains(h.Id)).ToDictionaryAsync(h => h.Id, ct);
        if (helyisegek.Count != idk.Count)
            throw UzletiHiba.NemTalalhato("A kért helyiségek közül nem mind létezik.");

        var most = Idopontok.Ezredre(ido.GetUtcNow().UtcDateTime);
        var azonosito = $"CK-{most:yyyyMMddHHmmss}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var cimkek = new List<Cimke>();
        foreach (var h in idk.Select(id => helyisegek[id]).OrderBy(h => h.Epulet).ThenBy(h => h.Szobaszam))
        {
            if (h.Vonalkod is null || !Kodolhato(h.Vonalkod, keres.Formatum))
                h.Vonalkod = await SzabadKodAsync($"H-{h.Id:D6}", ct);
            cimkek.Add(new Cimke(h.Vonalkod, $"{h.Epulet} {h.Szobaszam}", h.Megnevezes, h.Emelet));
            db.AuditNaplo.Add(Naplosor(nameof(Helyiseg), h.Id, h.Vonalkod, azonosito, most));
        }

        var pdf = Pdf(cimkek, keres.Formatum, elrendezes, azonosito);
        await db.SaveChangesAsync(ct);
        return pdf;
    }

    /// <summary>Az eszköz első aktív, vonalkódként használható és a formátumban kódolható kódja a <see cref="KodSorrend"/> szerint.</summary>
    private static string? NyomtathatoKod(Eszkoz e, CimkeKodFormatum formatum) =>
        e.Kodok
            .Where(k => k.Aktiv && k.KodTipus.VonalkodkentHasznalhato && Kodolhato(k.Ertek, formatum))
            .OrderBy(k => Array.IndexOf(KodSorrend, k.KodTipusId) is var i && i < 0 ? int.MaxValue : i)
            .ThenBy(k => k.Id)
            .Select(k => k.Ertek)
            .FirstOrDefault();

    /// <summary>Code 128 csak nyomtatható ASCII karaktert kódol; a QR-kód bármit, de a hossz mindkettőnél korlátos.</summary>
    private static bool Kodolhato(string kod, CimkeKodFormatum formatum) =>
        kod.Length is > 0 and <= 64 && (formatum == CimkeKodFormatum.QrKod || kod.All(c => c is >= ' ' and <= '~'));

    private async Task<string> UjBelsoKodAsync(Eszkoz e, CancellationToken ct)
    {
        var kod = await SzabadKodAsync($"BV-{e.Id:D8}", ct);
        e.Kodok.Add(new EszkozKod { KodTipusId = KodTipusok.BelsoVonalkod, Ertek = kod, ErtekNorm = BeolvasasSzolgaltatas.Normalizal(kod), Aktiv = true });
        return kod;
    }

    /// <summary>Az alapkód, vagy ha foglalt (eszközkód vagy helyiség vonalkódja), egy sorszámmal kiegészített változata.</summary>
    private async Task<string> SzabadKodAsync(string alap, CancellationToken ct)
    {
        for (var i = 0; ; i++)
        {
            var kod = i == 0 ? alap : $"{alap}-{i}";
            var norm = BeolvasasSzolgaltatas.Normalizal(kod);
            if (!await db.EszkozKodok.AnyAsync(k => k.ErtekNorm == norm, ct)
                && !await db.Helyisegek.AnyAsync(h => h.Vonalkod != null && h.Vonalkod.ToUpper() == norm, ct))
                return kod;
        }
    }

    private static AuditNaplo Naplosor(string entitas, long id, string kod, string azonosito, DateTime most) => new()
    {
        Entitas = entitas,
        EntitasId = id,
        Muvelet = NaploMuveletek.Cimkenyomtatas,
        UjErtekJson = JsonSerializer.Serialize(new { Kod = kod, Cimkeiv = azonosito }),
        Idopont = most,
    };

    private static CimkeElrendezes Ellenorzott(CimkeElrendezes? kert)
    {
        var e = kert ?? new CimkeElrendezes();
        if (e.Oszlopok is < 1 or > CimkeElrendezes.MaxOszlopok || e.Sorok is < 1 or > CimkeElrendezes.MaxSorok)
            throw UzletiHiba.Hibas($"Az ív 1–{CimkeElrendezes.MaxOszlopok} oszlopos és 1–{CimkeElrendezes.MaxSorok} soros lehet.");
        if (e.MargoFelul is < 0 or > 50 || e.MargoOldalt is < 0 or > 50 || e.Koz is < 0 or > 20)
            throw UzletiHiba.Hibas("A margó 0–50 mm, a címkék közötti hézag 0–20 mm lehet.");
        if (e.KihagyottHelyek < 0 || e.KihagyottHelyek >= e.Oszlopok * e.Sorok)
            throw UzletiHiba.Hibas("A kihagyott helyek száma kisebb legyen egy ív címkéinek számánál.");
        var (szelesseg, magassag) = Meret(e);
        if (szelesseg < CimkeElrendezes.MinCimkeSzelesseg || magassag < CimkeElrendezes.MinCimkeMagassag)
            throw UzletiHiba.Hibas(
                $"Ezzel az elrendezéssel a címke {szelesseg:0.#} × {magassag:0.#} mm lenne; legalább " +
                $"{CimkeElrendezes.MinCimkeSzelesseg} × {CimkeElrendezes.MinCimkeMagassag} mm kell a vonalkódnak.");
        return e;
    }

    private static (double Szelesseg, double Magassag) Meret(CimkeElrendezes e) =>
        ((A4Szelesseg - 2 * e.MargoOldalt - (e.Oszlopok - 1) * e.Koz) / e.Oszlopok,
         (A4Magassag - 2 * e.MargoFelul - (e.Sorok - 1) * e.Koz) / e.Sorok);

    private static string Svg(string kod, CimkeKodFormatum formatum) => formatum == CimkeKodFormatum.QrKod
        ? new BarcodeWriterSvg
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions { CharacterSet = "UTF-8", Margin = 0, Width = 120, Height = 120 },
        }.Write(kod).Content
        : new BarcodeWriterSvg
        {
            Format = BarcodeFormat.CODE_128,
            // A két oldali üres sáv (10 modul) kell a kézi olvasóknak a kód elejének és végének felismeréséhez.
            Options = new EncodingOptions { PureBarcode = true, Margin = 10, Width = 300, Height = 60 },
        }.Write(kod).Content;

    private static byte[] Pdf(List<Cimke> cimkek, CimkeKodFormatum formatum, CimkeElrendezes e, string azonosito)
    {
        var (szelesseg, magassag) = Meret(e);
        var helyek = e.Oszlopok * e.Sorok;
        var lista = Enumerable.Repeat<Cimke?>(null, e.KihagyottHelyek).Concat(cimkek).ToList();

        return Document.Create(doc =>
        {
            for (var lap = 0; lap * helyek < lista.Count; lap++)
            {
                var lapCimkei = lista.Skip(lap * helyek).Take(helyek).ToList();
                doc.Page(oldal =>
                {
                    oldal.Size(PageSizes.A4);
                    oldal.MarginVertical((float)e.MargoFelul, Unit.Millimetre);
                    oldal.MarginHorizontal((float)e.MargoOldalt, Unit.Millimetre);
                    oldal.DefaultTextStyle(t => t.FontSize(7));
                    oldal.Content().Column(oszlop =>
                    {
                        oszlop.Spacing((float)e.Koz, Unit.Millimetre);
                        for (var s = 0; s < e.Sorok; s++)
                        {
                            var sor = s;
                            // A kerekítés miatt a sor egy tizedmilliméterrel alacsonyabb, így a lap sosem csordul túl.
                            oszlop.Item().Height((float)(magassag - 0.1), Unit.Millimetre).Row(r =>
                            {
                                r.Spacing((float)e.Koz, Unit.Millimetre);
                                for (var o = 0; o < e.Oszlopok; o++)
                                {
                                    var index = sor * e.Oszlopok + o;
                                    var cimke = index < lapCimkei.Count ? lapCimkei[index] : null;
                                    r.RelativeItem().Element(c => CimkeRajz(c, cimke, formatum, magassag));
                                }
                            });
                        }
                    });
                });
            }
        }).WithMetadata(new DocumentMetadata { Title = $"Címkeív {azonosito}", Creator = "Leltárkezelő" }).GeneratePdf();
    }

    private static void CimkeRajz(IContainer c, Cimke? cimke, CimkeKodFormatum formatum, double magassag)
    {
        if (cimke is null)
            return;
        // Kis címkén a szöveg és a kód együtt kicsinyedik, hogy ne lógjon ki.
        c.Padding(2, Unit.Millimetre).ScaleToFit().Column(k =>
        {
            k.Item().Text(cimke.Cim).Bold().FontSize(8).ClampLines(1);
            if (cimke.Alcim is not null)
                k.Item().Text(cimke.Alcim).ClampLines(1);
            k.Item().Height((float)Math.Max(6, magassag * 0.45), Unit.Millimetre).AlignCenter().AlignMiddle().PaddingVertical(1, Unit.Millimetre)
                .Svg(Svg(cimke.Kod, formatum)).FitArea();
            k.Item().AlignCenter().Text(cimke.Kod).FontFamily(Fonts.CourierNew).FontSize(7);
            if (cimke.Megjegyzes is not null)
                k.Item().AlignCenter().Text(cimke.Megjegyzes).FontSize(6).ClampLines(1);
        });
    }
}
