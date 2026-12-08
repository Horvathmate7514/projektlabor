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

    /// <summary>Eszközriport Excelben a lista szűrőivel, a megadott csoportosítás szerint (D-054); a láthatóság a listáéval azonos.</summary>
    [HttpGet("riport.xlsx")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, XlsxTipus)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Riport(
        [FromQuery] EszkozSzuro szuro, [FromServices] TimeProvider ido, CancellationToken ct,
        [FromQuery] EszkozRiportCsoport csoport = EszkozRiportCsoport.Helyiseg)
    {
        var (sorok, szuroLeiras) = await eszkozok.RiportAsync(szuro, csoport, User, ct);
        var tartalom = EszkozRiportExcel.Keszites(csoport, sorok, szuroLeiras, ido.GetUtcNow().UtcDateTime);
        return File(tartalom, XlsxTipus, $"eszkozriport_{csoport.ToString().ToLowerInvariant()}.xlsx");
    }

    private const string XlsxTipus = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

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
