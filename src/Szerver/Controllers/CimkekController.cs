using LeltarKezelo.Kozos.Cimkek;
using LeltarKezelo.Szerver.Szolgaltatasok;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeltarKezelo.Szerver.Controllers;

/// <summary>Címkeív PDF-ben (kiegészítő funkció B, D-055); a nyomtatás naplózódik, ezért POST.</summary>
[ApiController]
[Route("api/cimkek")]
[Authorize(Roles = Jogosultsagok.LeltarKezeles)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status403Forbidden)]
[ProducesResponseType(StatusCodes.Status404NotFound)]
public class CimkekController(CimkeSzolgaltatas cimkek) : ControllerBase
{
    [HttpPost("eszkozok")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> Eszkozok(EszkozCimkeKeres keres, CancellationToken ct) =>
        File(await cimkek.EszkozCimkekAsync(keres, User, ct), "application/pdf", "eszkozcimkek.pdf");

    [HttpPost("helyisegek")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK, "application/pdf")]
    public async Task<IActionResult> Helyisegek(HelyisegCimkeKeres keres, CancellationToken ct) =>
        File(await cimkek.HelyisegCimkekAsync(keres, User, ct), "application/pdf", "helyisegcimkek.pdf");
}
