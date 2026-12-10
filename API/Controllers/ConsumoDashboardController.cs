using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Dashboard y reporte de consumo de insumos y productos de reventa, con proyeccion de compras y reglas de perecibilidad. Vive dentro del POS (pestana Consumo), asi que comparte el permiso de los pedidos comerciales.</summary>
[Authorize]
[Route("api/v1/logistica/consumo")]
[ExigePermiso("COMERCIAL.PEDIDOS_COMERCIALES")]
public class ConsumoDashboardController : BaseController
{
    private readonly IConsumoDashboardService _service;
    public ConsumoDashboardController(IConsumoDashboardService service) => _service = service;

    /// <summary>Consumo por dia y turno, por hora, lo mas consumido y la proyeccion de compras. Sin fechas = los ultimos 7 dias.</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] string? sucursal, [FromQuery] string? almacen, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno,
        [FromQuery] int horDesde = 0, [FromQuery] int horHasta = 23, [FromQuery] string? tipo = null, [FromQuery] string? grupo = null, [FromQuery] string? familia = null, [FromQuery] string? subfamilia = null,
        [FromQuery] bool soloPerecibles = false, [FromQuery] bool incluirOtros = false, [FromQuery] int diasBase = 14, [FromQuery] int diasCubrir = 7, [FromQuery] bool mismoDiaSemana = false)
    {
        var r = await _service.DashboardAsync(new ConsumoFiltro
        {
            CodSucursal = sucursal, CodAlmacen = almacen, Desde = desde, Hasta = hasta, CodTurno = turno, HorDesde = horDesde, HorHasta = horHasta, CodTipo = tipo, CodGrupo = grupo, CodFamilia = familia, CodSubFamilia = subfamilia,
            SoloPerecibles = soloPerecibles, IncluirOtros = incluirOtros, DiasBase = diasBase, DiasCubrir = diasCubrir, MismoDiaSemana = mismoDiaSemana
        });
        return r.Success ? Ok(r) : BadRequest(r);
    }

    /// <summary>Reglas de perecibilidad por familia, subfamilia o producto.</summary>
    [HttpGet("perecibilidad")]
    public async Task<IActionResult> Perecibilidad() { var r = await _service.PerecibilidadAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Grupo / familia / subfamilia con sus nombres, para elegir la clasificacion de una regla.</summary>
    [HttpGet("perecibilidad/clasificaciones")]
    public async Task<IActionResult> Clasificaciones() { var r = await _service.ClasificacionesAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Crea o actualiza (sin duplicar) la regla de un nivel; devuelve su numero.</summary>
    [HttpPut("perecibilidad")]
    public async Task<IActionResult> Guardar([FromBody] PerecibilidadGuardarDto dto) { var r = await _service.PerecibilidadGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("perecibilidad/{numPerecibilidad:int}")]
    public async Task<IActionResult> Eliminar(int numPerecibilidad) { var r = await _service.PerecibilidadEliminarAsync(numPerecibilidad); return r.Success ? Ok(r) : BadRequest(r); }
}
