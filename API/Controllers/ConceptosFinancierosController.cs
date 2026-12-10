using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Conceptos financieros (el hijo del módulo). La clave de un concepto viaja como "TIPO:CODIGO" (por ejemplo RND:COM).</summary>
[Authorize]
[Route("api/v1/finanzas/conceptos-financieros")]
[ExigePermiso("FINANZAS.CONCEPTOS_FINANCIEROS")]
public class ConceptosFinancierosController : BaseController
{
    private readonly IConceptosFinancierosService _service;
    public ConceptosFinancierosController(IConceptosFinancierosService service) => _service = service;

    private static (string Tipo, string Cod)? Clave(string clave)
    {
        var p = (clave ?? "").Split(':', 2);
        return p.Length == 2 && p[0].Length > 0 && p[1].Length > 0 ? (p[0], p[1]) : null;
    }

    /// <summary>Los conceptos de un tipo.</summary>
    [HttpGet("tipo/{tipo}")]
    public async Task<IActionResult> PorTipo(string tipo) { var r = await _service.ConceptosAsync(tipo); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{clave}")]
    public async Task<IActionResult> GetById(string clave)
    {
        if (Clave(clave) is not { } k) return BadRequest("La clave del concepto es TIPO:CODIGO.");
        var r = await _service.ConceptoAsync(k.Tipo, k.Cod); return r.Success ? Ok(r) : NotFound(r);
    }

    /// <summary>Alta y cambio: un solo SP (actualiza y, si no existe, inserta).</summary>
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] ConceptoFinancieroDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); var r = await _service.ConceptoGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] ConceptoFinancieroDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState); var r = await _service.ConceptoGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{clave}")]
    public async Task<IActionResult> Delete(string clave)
    {
        if (Clave(clave) is not { } k) return BadRequest("La clave del concepto es TIPO:CODIGO.");
        var r = await _service.ConceptoEliminarAsync(k.Tipo, k.Cod); return r.Success ? Ok(r) : BadRequest(r);
    }
}
