using LeltarKezelo.Kozos;
using LeltarKezelo.Kozos.Eszkozok;
using LeltarKezelo.Szerver.Szolgaltatasok;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeltarKezelo.Szerver.Controllers;

[ApiController]
[Route("api/eszkozok")]
public class EszkozokController(EszkozSzolgaltatas eszkozok, EszkozKezelesSzolgaltatas kezeles) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<LapozottLista<EszkozListaElem>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public Task<LapozottLista<EszkozListaElem>> Listazas([FromQuery] EszkozSzuro szuro, CancellationToken ct) =>
        eszkozok.ListazasAsync(szuro, User, ct);

    [HttpGet("{id:long}")]
    [ProducesResponseType<EszkozReszletek>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EszkozReszletek>> Reszletek(long id, CancellationToken ct)
    {
        var eszkoz = await eszkozok.ReszletekAsync(id, User, ct);
        return eszkoz is null ? Problem($"Nincs {id} azonosítójú eszköz.", statusCode: StatusCodes.Status404NotFound) : eszkoz;
    }

    [HttpPost]
    [Authorize(Roles = Jogosultsagok.LeltarKezeles)]
    [ProducesResponseType<EszkozReszletek>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<EszkozReszletek>> Felvetel(EszkozAdatok adatok, CancellationToken ct)
    {
        var id = await kezeles.FelvetelAsync(adatok, User, ct);
        return CreatedAtAction(nameof(Reszletek), new { id }, await eszkozok.ReszletekAsync(id, User, ct));
    }

    [HttpPut("{id:long}")]
    [Authorize(Roles = Jogosultsagok.LeltarKezeles)]
    [ProducesResponseType<EszkozReszletek>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<EszkozReszletek> Modositas(long id, EszkozAdatok adatok, CancellationToken ct)
    {
        await kezeles.ModositasAsync(id, adatok, User, ct);
        return (await eszkozok.ReszletekAsync(id, User, ct))!;
    }
}
