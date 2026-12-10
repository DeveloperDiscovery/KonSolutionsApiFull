using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>CONCILIACION BANCARIA: sube el extracto del banco a una tabla intermedia, lo cruza con las transacciones bancarias (clase BANCO) y cierra el periodo.
/// Permiso por el objeto FINANZAS.EXTRACTOS_BANCARIOS: GET consulta; POST carga un extracto; PUT concilia, ajusta, ignora, desconcilia, cierra y reabre (DELETE no se usa: un extracto se anula).
/// Las reglas estan en los SP del script 220.</summary>
[Authorize]
[Route("api/v1/finanzas/conciliacion-bancaria")]
[ExigePermiso("FINANZAS.EXTRACTOS_BANCARIOS")]
public class ConciliacionBancariaController : BaseController
{
    private readonly IConciliacionBancariaService _service;
    public ConciliacionBancariaController(IConciliacionBancariaService service) => _service = service;

    [HttpGet("loadcombos")]
    public async Task<IActionResult> Loadcombos() { var r = await _service.LoadcombosAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("extractos")]
    public async Task<IActionResult> Extractos([FromQuery] ExtractoSearchDto dto) { var r = await _service.SearchExtractosAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("extractos/{NUM_EXTRACTO:decimal}")]
    public async Task<IActionResult> Extracto(decimal NUM_EXTRACTO) { var r = await _service.GetExtractoAsync(NUM_EXTRACTO); return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Sube el extracto (las lineas ya leidas del archivo) a la tabla intermedia. Rechaza un archivo ya cargado (mismo hash) y marca como ignoradas las lineas ya cargadas en otro extracto.</summary>
    [HttpPost("extractos")]
    public async Task<IActionResult> Cargar([FromBody] ExtractoCargarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); var r = await _service.CargarExtractoAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut("extractos/{NUM_EXTRACTO:decimal}/anular")]
    public async Task<IActionResult> Anular(decimal NUM_EXTRACTO, [FromBody] ExtractoAnularDto dto)
    { var r = await _service.AnularExtractoAsync(NUM_EXTRACTO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Concilia solo lo seguro: numero de operacion e importe, o importe y fecha con una unica candidata. Lo dudoso queda como sugerido.</summary>
    [HttpPut("extractos/{NUM_EXTRACTO:decimal}/automatica")]
    public async Task<IActionResult> Automatica(decimal NUM_EXTRACTO, [FromBody] ConciliacionAutoDto dto)
    { var r = await _service.AutoAsync(NUM_EXTRACTO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Operaciones de libros que se pueden cruzar con la linea (o todas las abiertas de la cuenta si no se indica linea).</summary>
    [HttpGet("extractos/{NUM_EXTRACTO:decimal}/candidatos")]
    public async Task<IActionResult> Candidatos(decimal NUM_EXTRACTO, [FromQuery] int? NUM_LINEA, [FromQuery] int NUM_DIAS_TOLERANCIA = 3)
    { var r = await _service.CandidatosAsync(NUM_EXTRACTO, NUM_LINEA, NUM_DIAS_TOLERANCIA); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("extractos/{NUM_EXTRACTO:decimal}/manual")]
    public async Task<IActionResult> Manual(decimal NUM_EXTRACTO, [FromBody] ConciliacionManualDto dto)
    { var r = await _service.ManualAsync(NUM_EXTRACTO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La linea del banco no tiene operacion en libros (comision, interes, ITF): registra la operacion de banco y la cruza.</summary>
    [HttpPut("extractos/{NUM_EXTRACTO:decimal}/ajuste")]
    public async Task<IActionResult> Ajuste(decimal NUM_EXTRACTO, [FromBody] ConciliacionAjusteDto dto)
    { var r = await _service.AjusteAsync(NUM_EXTRACTO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("extractos/{NUM_EXTRACTO:decimal}/ignorar")]
    public async Task<IActionResult> Ignorar(decimal NUM_EXTRACTO, [FromBody] ConciliacionIgnorarDto dto)
    { var r = await _service.IgnorarAsync(NUM_EXTRACTO, dto); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Saldos de la cuenta a una fecha de corte: extracto, partidas de uno y otro lado, saldo ajustado y de libros.</summary>
    [HttpGet("resumen")]
    public async Task<IActionResult> Resumen([FromQuery] string COD_BANCO, [FromQuery] string NUM_CUENTA_BANCARIA, [FromQuery] DateTime? FEC_CORTE)
    { var r = await _service.ResumenAsync(COD_BANCO, NUM_CUENTA_BANCARIA, FEC_CORTE); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("conciliaciones")]
    public async Task<IActionResult> Conciliaciones([FromQuery] string? COD_BANCO, [FromQuery] string? NUM_CUENTA_BANCARIA, [FromQuery] string? COD_ESTADO)
    { var r = await _service.SearchConciliacionesAsync(COD_BANCO, NUM_CUENTA_BANCARIA, COD_ESTADO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("conciliaciones/{NUM_CONCILIACION:decimal}")]
    public async Task<IActionResult> Conciliacion(decimal NUM_CONCILIACION) { var r = await _service.GetConciliacionAsync(NUM_CONCILIACION); return r.Success ? Ok(r) : NotFound(r); }

    [HttpPut("conciliaciones/{NUM_CONCILIACION:decimal}/grupos/{NUM_GRUPO:int}/desconciliar")]
    public async Task<IActionResult> Desconciliar(decimal NUM_CONCILIACION, int NUM_GRUPO)
    { var r = await _service.DesconciliarAsync(NUM_CONCILIACION, NUM_GRUPO, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("conciliaciones/{NUM_CONCILIACION:decimal}/cerrar")]
    public async Task<IActionResult> Cerrar(decimal NUM_CONCILIACION, [FromBody] ConciliacionCerrarDto dto)
    { var r = await _service.CerrarAsync(NUM_CONCILIACION, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("conciliaciones/{NUM_CONCILIACION:decimal}/reabrir")]
    public async Task<IActionResult> Reabrir(decimal NUM_CONCILIACION)
    { var r = await _service.ReabrirAsync(NUM_CONCILIACION, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
