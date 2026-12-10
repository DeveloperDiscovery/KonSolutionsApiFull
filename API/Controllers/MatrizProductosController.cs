using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Matrices de grupos, familias y sub familias de productos: listado por nivel (GRU, FAM, SUB) y guardado en bloque de una pestana.
/// Ver pide el permiso de familias de producto; guardar tambien.</summary>
[Authorize]
[Route("api/v1/estandar/matriz-productos")]
[ExigePermiso("ESTANDAR.FAMILIAS_PRODUCTO")]
public class MatrizProductosController : BaseController
{
    private readonly IMatrizProductosService _service;
    public MatrizProductosController(IMatrizProductosService service) => _service = service;

    [HttpGet("{nivel}")]
    public async Task<IActionResult> Listar(string nivel)
    { var r = await _service.ListarAsync(nivel); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("guardar")]
    public async Task<IActionResult> Guardar([FromBody] MatrizProductosGuardarDto dto)
    { var r = await _service.GuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
