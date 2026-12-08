using System.Text.Json.Serialization;

namespace LeltarKezelo.Kozos.Cimkek;

[JsonConverter(typeof(JsonStringEnumConverter<CimkeKodFormatum>))]
public enum CimkeKodFormatum
{
    /// <summary>Egydimenziós vonalkód (Code 128): a kézi olvasók mind ismerik.</summary>
    Vonalkod,
    /// <summary>QR-kód: kisebb helyen is olvasható, a kamerás beolvasás is felismeri.</summary>
    QrKod,
}

/// <summary>
/// Az öntapadós etikettív elrendezése A4-es lapon, milliméterben (kiegészítő funkció B, D-055).
/// Az alapérték a gyakori 3 × 8-as (70 × 37 mm-es) ív.
/// </summary>
public sealed record CimkeElrendezes
{
    public const int MaxOszlopok = 6;
    public const int MaxSorok = 16;
    public const double MinCimkeSzelesseg = 25;
    public const double MinCimkeMagassag = 15;

    public int Oszlopok { get; init; } = 3;
    public int Sorok { get; init; } = 8;
    public double MargoFelul { get; init; } = 0;
    public double MargoOldalt { get; init; } = 0;
    /// <summary>A címkék közötti hézag vízszintesen és függőlegesen.</summary>
    public double Koz { get; init; } = 0;
    /// <summary>Egy részben már felhasznált ív esetén ennyi címkehely marad üresen az elején.</summary>
    public int KihagyottHelyek { get; init; } = 0;
}

/// <summary>Eszközcímkék: a megadott eszközök vagy egy helyiség összes élő eszköze.</summary>
public sealed record EszkozCimkeKeres(
    IReadOnlyList<long>? EszkozIdk = null,
    long? HelyisegId = null,
    CimkeKodFormatum Formatum = CimkeKodFormatum.Vonalkod,
    CimkeElrendezes? Elrendezes = null)
{
    public const int MaxCimkek = 1000;
}

/// <summary>Helyiségcímkék: a helyiség vonalkódjával a leltározó a beolvasás elején kiválaszthatja a helyiséget.</summary>
public sealed record HelyisegCimkeKeres(
    IReadOnlyList<long> HelyisegIdk,
    CimkeKodFormatum Formatum = CimkeKodFormatum.Vonalkod,
    CimkeElrendezes? Elrendezes = null);
