using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Estandar;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Layout de las grillas del usuario autenticado (anchos, alto, orden y filtros). No exige permiso de pantalla: es preferencia personal.</summary>
[Authorize]
[Route("api/v1/estandar/grillas-layout")]
public class GrillasLayoutController : BaseController
{
    private readonly IGrillasLayoutService _service;
    public GrillasLayoutController(IGrillasLayoutService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Listar()
    { var r = await _service.ListarAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Guardar([FromBody] GrillaLayout dto)
    { var r = await _service.GuardarAsync(GetCodUsuario(), dto); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Restablece una grilla (?grilla=clave) o todas las del usuario si no se indica.</summary>
    [HttpDelete]
    public async Task<IActionResult> Restablecer([FromQuery] string? grilla)
    { var r = await _service.RestablecerAsync(GetCodUsuario(), grilla); return r.Success ? Ok(r) : BadRequest(r); }
}
