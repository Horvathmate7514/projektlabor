using System.Text.Json.Serialization;

namespace LeltarKezelo.Kozos.Eszkozok;

/// <summary>Mi szerint csoportosítja az eszközriport a tételeket (kiírás 14. pont, D-054).</summary>
[JsonConverter(typeof(JsonStringEnumConverter<EszkozRiportCsoport>))]
public enum EszkozRiportCsoport
{
    Helyiseg,
    Felelos,
    Tipus,
    Allapot,
    Korzet,
}

/// <summary>Az eszközriport egy sora; a <see cref="Csoport"/> a választott csoportosítás értéke.</summary>
public sealed record EszkozRiportSor(
    string Csoport,
    long EszkozId,
    string Megnevezes,
    string? SapSzam,
    string? LeltariSzam,
    string? EszkozTipus,
    string LeltarkorzetKod,
    string Allapot,
    string? Helyiseg,
    string? Felelos,
    int Mennyiseg,
    string? MennyisegiEgyseg,
    decimal? Ertek,
    DateOnly? BeszerzesDatuma,
    int AllapotSorrend)
{
    public const string NincsMegadva = "(nincs megadva)";
    public const int MaxSorok = 50_000;

    public static string CsoportNev(EszkozRiportCsoport csoport) => csoport switch
    {
        EszkozRiportCsoport.Helyiseg => "Helyiség",
        EszkozRiportCsoport.Felelos => "Felelős személy",
        EszkozRiportCsoport.Tipus => "Eszköztípus",
        EszkozRiportCsoport.Allapot => "Állapot",
        EszkozRiportCsoport.Korzet => "Leltárkörzet",
        _ => csoport.ToString(),
    };
}
