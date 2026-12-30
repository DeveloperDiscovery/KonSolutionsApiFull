using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Estandar;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Sub-grilla "Dominios de correo de la empresa" del diálogo de Empresas. Usa el
/// mismo permiso que Empresas (ESTANDAR.EMPRESAS): no tiene pantalla propia, siempre se
/// edita desde dentro del diálogo de la empresa dueña.</summary>
[Authorize]
[Route("api/v1/estandar/empresas-dominios-correo")]
[ExigePermiso("ESTANDAR.EMPRESAS")]
public class EmpresasDominiosCorreoController : BaseController
{
    private readonly IEmpresasDominiosCorreoService _service;
    public EmpresasDominiosCorreoController(IEmpresasDominiosCorreoService service) => _service = service;

    [HttpGet("{COD_EMPRESA}")]
    public async Task<IActionResult> GetByEmpresa(string COD_EMPRESA)
    { var r = await _service.GetByEmpresaAsync(COD_EMPRESA); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] EmpresasDominiosCorreoInsertDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      var r = await _service.InsertAsync(dto);
      return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpDelete("{COD_EMPRESA_DOMINIO}")]
    public async Task<IActionResult> Delete(int COD_EMPRESA_DOMINIO)
    { var r = await _service.DeleteAsync(COD_EMPRESA_DOMINIO); return r.Success ? Ok(r) : BadRequest(r); }
}
