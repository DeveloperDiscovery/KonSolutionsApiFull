using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Ingenieria;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Variantes de los componentes de una versión de diseño (script 386): cada variante tiene nombre, colores, ruta propia opcional e insumos. La primera es la principal.</summary>
[Authorize]
[Route("api/v1/ingenieria/disenos-componente-variantes")]
[ExigePermiso("INGENIERIA.DISENOS_VERSION")]
public class DisenosComponenteVariantesController : BaseController
{
    private readonly IDisenosComponenteVariantesService _service;
    public DisenosComponenteVariantesController(IDisenosComponenteVariantesService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string codDiseno, [FromQuery] int numVersion, [FromQuery] string? codSector = null, [FromQuery] string? codComponente = null)
    {
        if (string.IsNullOrWhiteSpace(codDiseno) || numVersion <= 0) return BadRequest("Indique el diseño y la versión.");
        var r = await _service.GetAllAsync(codDiseno, numVersion, codSector, codComponente);
        return r.Success ? Ok(r) : BadRequest(r);
    }

    /// <summary>Deja al componente con exactamente las variantes enviadas.</summary>
    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] DisenoComponenteVariantesGuardarDto dto)
    {
        if (dto is null || string.IsNullOrWhiteSpace(dto.COD_DISENO) || dto.NUM_VERSION <= 0 || string.IsNullOrWhiteSpace(dto.COD_COMPONENTE_PRODUCTO)) return BadRequest("Indique el diseño, la versión y el componente.");
        var r = await _service.GuardarAsync(dto, GetCodUsuario(), GetEstacion());
        return r.Success ? Ok(r) : BadRequest(r);
    }
}

/// <summary>Los colores de una versión de diseño, para ofrecerlos en la matriz del pedido. Es la unión de los colores de las variantes de todos sus componentes.</summary>
[Authorize]
[Route("api/v1/comercial/disenos-colores")]
[ExigePermiso("COMERCIAL.PEDIDOS_COMERCIALES")]
public class DisenosColoresController : BaseController
{
    private readonly IDisenosComponenteVariantesService _service;
    public DisenosColoresController(IDisenosComponenteVariantesService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> Colores([FromQuery] string codDiseno, [FromQuery] int numVersion)
    {
        if (string.IsNullOrWhiteSpace(codDiseno) || numVersion <= 0) return BadRequest("Indique el diseño y la versión.");
        var r = await _service.ColoresAsync(codDiseno, numVersion);
        return r.Success ? Ok(r) : BadRequest(r);
    }
}
