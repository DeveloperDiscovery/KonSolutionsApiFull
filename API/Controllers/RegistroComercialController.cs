using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Registro Comercial por matrices (script 372): la estructura de filas / columnas / datos que vale para un grupo, familia y sub familia (código 00000 en familia o sub familia = todas las de abajo) y el producto del catálogo de cada celda con su stock.</summary>
[Authorize]
[Route("api/v1/comercial/registro-comercial")]
[ExigePermiso("COMERCIAL.PEDIDOS_COMERCIALES_DETALLE")]
public class RegistroComercialController : BaseController
{
    private readonly IRegistroComercialService _service;
    public RegistroComercialController(IRegistroComercialService service) => _service = service;

    [HttpGet("estructura")]
    public async Task<IActionResult> Estructura([FromQuery] string grupo, [FromQuery] string? familia, [FromQuery] string? sub) { var r = await _service.EstructuraAsync(grupo, familia, sub); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("resolver")]
    public async Task<IActionResult> Resolver([FromBody] RcResolverDto dto) { var r = await _service.ResolverAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Pedido de producción programada: crea (o reutiliza) un producto en el catálogo por cada celda, con sus especificaciones; todo o nada.</summary>
    [HttpPost("crear-productos")]
    public async Task<IActionResult> CrearProductos([FromBody] RcResolverDto dto) { var r = await _service.CrearProductosAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Las líneas de un pedido o cotización con las especificaciones del Registro Comercial de cada producto, para reagruparlas en matriz.</summary>
    [HttpGet("pedido/{clase}/{tipo}/{num:decimal}")]
    public async Task<IActionResult> Pedido(string clase, string tipo, decimal num) { var r = await _service.PedidoAsync(clase, tipo, num); return r.Success ? Ok(r) : BadRequest(r); }
}
