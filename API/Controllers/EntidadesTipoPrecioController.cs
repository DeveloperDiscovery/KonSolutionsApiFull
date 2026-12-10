using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Tipo de precio con el que se trabaja con la entidad (script 371).</summary>
[Authorize]
[Route("api/v1/estandar/entidades-tipo-precio")]
[ExigePermiso("ESTANDAR.ENTIDADES")]
public class EntidadesTipoPrecioController : BaseController
{
    private readonly IEntidadesTipoPrecioService _service;
    public EntidadesTipoPrecioController(IEntidadesTipoPrecioService service) => _service = service;

    [HttpGet("{codEntidad:decimal}")]
    public async Task<IActionResult> Obtener(decimal codEntidad) { var r = await _service.ObtenerAsync(codEntidad); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Asigna el tipo de precio; sin valor lo quita.</summary>
    [HttpPut("{codEntidad:decimal}")]
    public async Task<IActionResult> Asignar(decimal codEntidad, [FromBody] EntidadTipoPrecioDto dto) { var r = await _service.AsignarAsync(codEntidad, dto?.COD_TIPO_PRECIO, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
public class EntidadTipoPrecioDto { public int? COD_TIPO_PRECIO { get; set; } }
