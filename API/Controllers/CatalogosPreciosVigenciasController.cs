using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Repositories;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Vigencias de los catálogos de precios (cuándo vale cada catálogo). Usa el permiso de los catálogos de precios: GET = consultar, POST = nuevo, PUT = modificar, DELETE = eliminar.</summary>
[Authorize]
[Route("api/v1/comercial/catalogos-precios-vigencias")]
[ExigePermiso("COMERCIAL.CATALOGOS_PRECIOS")]
public class CatalogosPreciosVigenciasController : BaseController
{
    private readonly CatalogosPreciosVigenciasRepository _repo;
    public CatalogosPreciosVigenciasController(CatalogosPreciosVigenciasRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> PorCatalogo([FromQuery] int catalogo)
    {
        try { var d = (await _repo.PorCatalogoAsync(catalogo)).ToList(); return Ok(ApiResponse<IEnumerable<CatalogoVigencia>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<CatalogoVigencia>>.Fail(ex.Message)); }
    }

    [HttpGet("canales")]
    public async Task<IActionResult> Canales()
    {
        try { var d = (await _repo.CanalesAsync()).ToList(); return Ok(ApiResponse<IEnumerable<CatalogoCanalOpcion>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<CatalogoCanalOpcion>>.Fail(ex.Message)); }
    }

    [HttpPost]
    public async Task<IActionResult> Nuevo([FromBody] CatalogoVigenciaDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        dto.NUM_VIGENCIA = null;
        var err = await _repo.GuardarAsync(dto, GetCodUsuario(), GetEstacion());
        return err is null ? StatusCode(201, ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    [HttpPut]
    public async Task<IActionResult> Modificar([FromBody] CatalogoVigenciaDto dto)
    {
        if (!ModelState.IsValid || dto.NUM_VIGENCIA is null) return BadRequest(ApiResponse<bool>.Fail("Falta la vigencia a modificar."));
        var err = await _repo.GuardarAsync(dto, GetCodUsuario(), GetEstacion());
        return err is null ? Ok(ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }

    [HttpDelete("{vigencia:int}")]
    public async Task<IActionResult> Eliminar(int vigencia)
    {
        var err = await _repo.EliminarAsync(vigencia);
        return err is null ? Ok(ApiResponse<bool>.Ok(true)) : BadRequest(ApiResponse<bool>.Fail(err));
    }
}
