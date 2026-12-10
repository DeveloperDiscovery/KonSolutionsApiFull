using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Repositories;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Grupos / familias / subfamilias que se comportan como COMBO (pestaña Productos > Combos de la configuración general).</summary>
[Authorize]
[Route("api/v1/estandar/configuracion-general/combos")]
[ExigePermiso("ESTANDAR.CONFIGURACION_GENERAL")]
public class ConfiguracionGeneralCombosController : BaseController
{
    private readonly ConfiguracionGeneralCombosRepository _repo;
    public ConfiguracionGeneralCombosController(ConfiguracionGeneralCombosRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try { var d = (await _repo.ShowallAsync()).ToList(); return Ok(ApiResponse<IEnumerable<ConfiguracionGeneralCombo>>.Ok(d, total: d.Count)); }
        catch (Exception ex) { return BadRequest(ApiResponse<IEnumerable<ConfiguracionGeneralCombo>>.Fail(ex.Message)); }
    }

    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] ConfiguracionGeneralComboInsertDto dto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var r = ApiResponse<WriteResult>.FromWriteResult(await _repo.InsertAsync(dto, GetCodUsuario(), GetEstacion()), "Agregado a la lista de combos.");
        return r.Success ? StatusCode(201, r) : BadRequest(r);
    }

    [HttpDelete("{num:int}")]
    public async Task<IActionResult> Delete(int num)
    {
        var r = ApiResponse<WriteResult>.FromWriteResult(await _repo.DeleteAsync(num), "Quitado de la lista de combos.");
        return r.Success ? Ok(r) : BadRequest(r);
    }
}
