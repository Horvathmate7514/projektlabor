using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;

namespace Leltarkezelo.Client.Szolgaltatasok;

public sealed partial class ApiKliens
{
    // A DTO-k és az útvonalak változatlanul a közös projektből származnak.
    public Task<T> AdatokAsync<T>(string utvonal, object? szuro = null, CancellationToken ct = default) =>
        GetAsync<T>(utvonal + SzuroParameterek(szuro), ct);

    public async Task<T> MentesAsync<T>(string utvonal, object adat, bool modositas = false, CancellationToken ct = default)
    {
        using var keres = new HttpRequestMessage(modositas ? HttpMethod.Put : HttpMethod.Post, utvonal)
        { Content = JsonContent.Create(adat, options: Json) };
        return await KuldesAsync<T>(keres, bejelentkezes: false, ct);
    }

    public async Task<byte[]> FajlAsync(string utvonal, object? szuro = null, CancellationToken ct = default)
    {
        using var keres = new HttpRequestMessage(HttpMethod.Get, utvonal + SzuroParameterek(szuro));
        using var valasz = await KuldesAsync(keres, bejelentkezes: false, ct);
        return await valasz.Content.ReadAsByteArrayAsync(ct);
    }

    /// <summary>POST JSON-kéréssel előállított fájl (pl. címkeív PDF) letöltése.</summary>
    public async Task<byte[]> FajlKeresAsync(string utvonal, object adat, CancellationToken ct = default)
    {
        using var keres = new HttpRequestMessage(HttpMethod.Post, utvonal) { Content = JsonContent.Create(adat, options: Json) };
        using var valasz = await KuldesAsync(keres, bejelentkezes: false, ct);
        return await valasz.Content.ReadAsByteArrayAsync(ct);
    }

    private static string SzuroParameterek(object? szuro)
    {
        if (szuro is null) return "";
        var parameterek = szuro.GetType().GetProperties().Select(p =>
        {
            var ertek = p.GetValue(szuro);
            return (p.Name, ertek switch
            {
                DateOnly nap => (object)nap.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                DateTime ido => ido.ToString("O", CultureInfo.InvariantCulture),
                _ => ertek,
            });
        }).ToArray();
        return Lekerdezes(parameterek);
    }
}
