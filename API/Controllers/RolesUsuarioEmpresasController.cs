using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Seguridad;

namespace KonSolutionsApi.API.Controllers;

[Authorize]
[Route("api/v1/seguridad/roles-usuario-empresas")]
[ExigePermiso("SEGURIDAD.ROLES_USUARIO_EMPRESAS")]
public class RolesUsuarioEmpresasController : BaseController
{
    private readonly IRolesUsuarioEmpresasService _service;
    public RolesUsuarioEmpresasController(IRolesUsuarioEmpresasService service) => _service = service;

    [HttpGet("por-rol/{COD_ROL_USUARIO}")]
    public async Task<IActionResult> GetByRol(string COD_ROL_USUARIO)
    { var r = await _service.GetByRolAsync(COD_ROL_USUARIO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{COD_ROL_USUARIO}/{COD_EMPRESA}")]
    public async Task<IActionResult> GetById(string COD_ROL_USUARIO, string COD_EMPRESA)
    { var r = await _service.GetByIdAsync(COD_ROL_USUARIO, COD_EMPRESA); return r.Success ? Ok(r) : NotFound(r); }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] RolesUsuarioEmpresasSearchDto dto)
    { var r = await _service.SearchAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    [Authorize(Policy = "Administrador")]
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] RolesUsuarioEmpresasInsertDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.InsertAsync(dto, GetCodUsuario(), GetEstacion());
      return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [Authorize(Policy = "Administrador")]
    [HttpDelete("{COD_ROL_USUARIO}/{COD_EMPRESA}")]
    public async Task<IActionResult> Delete(string COD_ROL_USUARIO, string COD_EMPRESA)
    { var r = await _service.DeleteAsync(COD_ROL_USUARIO, COD_EMPRESA); return r.Success ? Ok(r) : BadRequest(r); }
}
