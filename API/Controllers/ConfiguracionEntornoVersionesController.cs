using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Repositories;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Versiones del entorno (Configuracion general > Entorno: Apariencia, Grillas, Inputs y Navegacion; una version para todas).</summary>
[Authorize]
[Route("api/v1/estandar/configuracion-general/entorno-versiones")]
[ExigePermiso("ESTANDAR.CONFIGURACION_GENERAL")]
public class ConfiguracionEntornoVersionesController : BaseController
{
    private readonly ConfiguracionEntornoVersionesRepository _repo;
    public ConfiguracionEntornoVersionesController(ConfiguracionEntornoVersionesRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try { var d = (await _repo.ShowallAsync()).ToList(); return Ok(ApiResponse<IEnumerable<ConfiguracionEntornoVersion>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ConfiguracionEntornoVersion>>.Fail(ex.Message)); }
    }

    /// <summary>Guarda el entorno actual con ese nombre (si ya existe, lo reemplaza).</summary>
    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] ConfiguracionEntornoVersionGuardarDto dto)
    {
        try { var n = await _repo.GuardarAsync(dto.DES_VERSION ?? "", GetCodUsuario(), GetEstacion()); return StatusCode(201, ApiResponse<short>.Ok(n)); }
        catch (Exception ex) { return BadRequest(ApiResponse<short>.Fail(ex.Message)); }
    }

    /// <summary>Vuelve a poner en la configuracion general los valores de esa version.</summary>
    [HttpPost("{num:int}/aplicar")]
    public async Task<IActionResult> Aplicar(int num)
    {
        try { await _repo.AplicarAsync((short)num, GetCodUsuario(), GetEstacion()); return Ok(ApiResponse<bool>.Ok(true)); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }

    [HttpDelete("{num:int}")]
    public async Task<IActionResult> Eliminar(int num)
    {
        try { await _repo.EliminarAsync((short)num); return Ok(ApiResponse<bool>.Ok(true)); }
        catch (Exception ex) { return BadRequest(ApiResponse<bool>.Fail(ex.Message)); }
    }
}
