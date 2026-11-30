namespace LeltarKezelo.Kozos.Eszkozok;

/// <summary>
/// Új eszköz felvitele vagy egy meglévő alapadatainak módosítása (11. alkalom, UC-11).
/// A <c>Verzio</c> a részletekben kapott érték: ha megvan, és közben más módosította az eszközt, a mentés 409 (D-052).
/// Az állapot, a hely és a felelős külön végponton változik, mert azoknak története van (D-011, F-26).
/// </summary>
public sealed record EszkozAdatok(
    string Megnevezes,
    long LeltarkorzetId,
    long? EszkozTipusId,
    int ElvartMennyiseg,
    string? MennyisegiEgyseg,
    decimal? Ertek,
    DateOnly? BeszerzesDatuma,
    string? Megjegyzes,
    IReadOnlyList<EszkozKodBevitel> Kodok,
    string? Verzio = null)
{
    public const int MaxMegnevezesHossz = 200;
    public const int MaxKodHossz = 64;
}

public sealed record EszkozKodBevitel(long KodTipusId, string Ertek);
