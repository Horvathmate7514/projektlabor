namespace LeltarKezelo.Kozos.Eszkozok;

public sealed record EszkozSzuro
{
    public const int MaxOldalMeret = 200;

    public string? Kereses { get; init; }
    public long? LeltarkorzetId { get; init; }
    public long? EszkozTipusId { get; init; }
    public long? EszkozAllapotId { get; init; }
    public long? HelyisegId { get; init; }
    public long? FelelosId { get; init; }
    /// <summary>Csak az adott leltáridőszak elvárt tételei közé tartozó eszközök.</summary>
    public long? LeltarIdoszakId { get; init; }
    /// <summary>Igaz: csak a megszűnt (selejtezett, elveszett stb.), hamis: csak az élő eszközök; üres: mind.</summary>
    public bool? Megszunt { get; init; }
    public long? KodTipusId { get; init; }
    public decimal? ErtekTol { get; init; }
    public decimal? ErtekIg { get; init; }
    public DateOnly? BeszerzesTol { get; init; }
    public DateOnly? BeszerzesIg { get; init; }
    /// <summary>megnevezes (alapértelmezett), korzet, tipus, allapot, ertek, beszerzes, id</summary>
    public string? Rendezes { get; init; }
    public bool Csokkeno { get; init; }
    public int Oldal { get; init; } = 1;
    public int OldalMeret { get; init; } = 50;
}
