using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Especificaciones técnicas (marcas, modelos, colores, tallas...) asignadas a UNA purchase order del cliente (script 382). Todo por query string: NUM_PURCHASE_ORDER es texto libre y puede traer barras o puntos.</summary>
[Authorize]
[Route("api/v1/comercial/entidades-purchase-orders-especificaciones-po")]
[ExigePermiso("COMERCIAL.ENTIDADES_PURCHASE_ORDERS")]
public class PoEspecificacionesController : BaseController
{
    private readonly IPoEspecificacionesService _service;
    public PoEspecificacionesController(IPoEspecificacionesService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] decimal codEntidad, [FromQuery] string numPurchaseOrder)
    {
        if (codEntidad <= 0 || string.IsNullOrWhiteSpace(numPurchaseOrder)) return BadRequest("Indique el cliente y la purchase order.");
        var r = await _service.GetAllAsync(codEntidad, numPurchaseOrder);
        return r.Success ? Ok(r) : BadRequest(r);
    }

    /// <summary>Deja la PO con exactamente los ítems enviados.</summary>
    [HttpPost]
    public async Task<IActionResult> Set([FromBody] PoEspecificacionesSetDto dto)
    {
        if (dto is null || dto.COD_ENTIDAD is null || string.IsNullOrWhiteSpace(dto.NUM_PURCHASE_ORDER)) return BadRequest("Indique el cliente y la purchase order.");
        var r = await _service.SetAsync(dto, GetCodUsuario(), GetEstacion());
        return r.Success ? Ok(r) : BadRequest(r);
    }
}
