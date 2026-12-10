using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Tipos de conceptos financieros (el padre del módulo).</summary>
[Authorize]
[Route("api/v1/finanzas/tipos-conceptos-financieros")]
[ExigePermiso("FINANZAS.TIPOS_CONCEPTOS_FINANCIEROS")]
public class TiposConceptosFinancierosController : BaseController
{
    private readonly IConceptosFinancierosService _service;
    public TiposConceptosFinancierosController(IConceptosFinancierosService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll() { var r = await _service.TiposAsync(null); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? search) { var r = await _service.TiposAsync(search); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("combobox")]
    public async Task<IActionResult> Combobox() { var r = await _service.TiposComboboxAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{cod}")]
    public async Task<IActionResult> GetById(string cod) { var r = await _service.TipoAsync(cod); return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Alta y cambio: un solo SP (actualiza y, si no existe, inserta).</summary>
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] TipoConceptoFinancieroDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); var r = await _service.TipoGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] TipoConceptoFinancieroDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); var r = await _service.TipoGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{cod}")]
    public async Task<IActionResult> Delete(string cod) { var r = await _service.TipoEliminarAsync(cod); return r.Success ? Ok(r) : BadRequest(r); }
}
