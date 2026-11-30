using System.Net;
using System.Net.Http.Json;
using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Leltar;
using LeltarKezelo.Kozos.Naplo;

namespace LeltarKezelo.Szerver.Tesztek;

/// <summary>Leltárjegyzőkönyv PDF (kiegészítő funkció B, 12. alkalom, D-050).</summary>
public class JegyzokonyvTesztek(LeltarGyar gyar) : IClassFixture<LeltarGyar>
{
    [Fact]
    public async Task Csak_lezart_idoszakrol_keszul_es_a_generalas_naplozodik()
    {
        var felelos = await gyar.BejelentkezettKliensAsync(LeltarGyar.Felelos);
        var idoszak = await (await felelos.PostAsJsonAsync(ApiUtvonalak.LeltarIdoszakok,
            new LeltarIdoszakLetrehozas("Jegyzőkönyv teszt", LeltarIdoszakTipus.Rendkivuli, new DateOnly(2026, 11, 1))))
            .Content.ReadFromJsonAsync<LeltarIdoszakAdat>();
        (await felelos.PostAsync(ApiUtvonalak.Nyitas(idoszak!.Id), null)).EnsureSuccessStatusCode();

        var nyitott = await felelos.GetAsync(ApiUtvonalak.Jegyzokonyv(idoszak.Id));
        (await felelos.PostAsync(ApiUtvonalak.Lezaras(idoszak.Id), null)).EnsureSuccessStatusCode();
        var lezart = await felelos.GetAsync(ApiUtvonalak.Jegyzokonyv(idoszak.Id));
        var pdf = await lezart.Content.ReadAsByteArrayAsync();
        var naplo = (await felelos.GetFromJsonAsync<LapozottLista<NaploElem>>(
            $"{ApiUtvonalak.AuditNaplo}?entitas=LeltarJegyzokonyv&entitasId={idoszak.Id}"))!.Elemek;
        var leltarozo = await (await gyar.BejelentkezettKliensAsync(LeltarGyar.Leltarozo)).GetAsync(ApiUtvonalak.Jegyzokonyv(idoszak.Id));

        Assert.Equal(HttpStatusCode.Conflict, nyitott.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lezart.StatusCode);
        Assert.Equal("application/pdf", lezart.Content.Headers.ContentType!.MediaType);
        Assert.Equal("%PDF"u8.ToArray(), pdf[..4]);
        Assert.Single(naplo);
        Assert.Equal(HttpStatusCode.Forbidden, leltarozo.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await felelos.GetAsync(ApiUtvonalak.Jegyzokonyv(99999))).StatusCode);
    }
}
