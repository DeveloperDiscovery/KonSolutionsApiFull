using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Cotización individual (costeada) de una prenda de exportación (script 369): costos por agrupador en tres bases (promedio de planta, reposición, mercado), mano de obra formulada, gastos de exportación y precio FOB o CIF.</summary>
[Authorize]
[Route("api/v1/comercial/cotizaciones-costeadas")]
[ExigePermiso("COMERCIAL.COTIZACIONES_COSTEADAS")]
public class CotizacionesCosteadasController : BaseController
{
    private readonly ICotizacionCosteadaService _service;
    public CotizacionesCosteadasController(ICotizacionCosteadaService service) => _service = service;

    [HttpGet("combos")]
    public async Task<IActionResult> Combos() { var r = await _service.CombosAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet]
    public async Task<IActionResult> Listar() { var r = await _service.ListarAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{num:int}")]
    public async Task<IActionResult> Obtener(int num) { var r = await _service.ObtenerAsync(num); return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Crea la cotización (en edición) con sus costos; devuelve su número.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CotCostFicha ficha) { ficha.NUM_COTIZACION_COSTEADA = null; var r = await _service.GuardarAsync(ficha, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Cambia una cotización en edición (cabecera y todos sus costos).</summary>
    [HttpPut("{num:int}")]
    public async Task<IActionResult> Modificar(int num, [FromBody] CotCostFicha ficha) { ficha.NUM_COTIZACION_COSTEADA = num; var r = await _service.GuardarAsync(ficha, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{num:int}/aprobar")]
    public async Task<IActionResult> Aprobar(int num) { var r = await _service.AprobarAsync(num, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Anula la cotización (no se borra).</summary>
    [HttpDelete("{num:int}")]
    public async Task<IActionResult> Anular(int num) { var r = await _service.AnularAsync(num, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
