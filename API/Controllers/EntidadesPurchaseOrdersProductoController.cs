using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Grupo / familia / sub familia de producto de las Purchase Orders del cliente (script 379). Va aparte de la cabecera de la PO: los SP de la PO no se tocan.</summary>
[Authorize]
[Route("api/v1/comercial/entidades-purchase-orders-producto")]
[ExigePermiso("COMERCIAL.ENTIDADES_PURCHASE_ORDERS")]
public class EntidadesPurchaseOrdersProductoController : BaseController
{
    private readonly IEntidadesPurchaseOrdersProductoService _service;
    public EntidadesPurchaseOrdersProductoController(IEntidadesPurchaseOrdersProductoService service) => _service = service;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] decimal codEntidad)
    {
        if (codEntidad <= 0) return BadRequest("Indique el cliente.");
        var r = await _service.GetAllAsync(codEntidad);
        return r.Success ? Ok(r) : BadRequest(r);
    }

    [HttpPost]
    public async Task<IActionResult> Set([FromBody] EntidadesPurchaseOrdersProducto dto)
    {
        if (dto is null || dto.COD_ENTIDAD is null || string.IsNullOrWhiteSpace(dto.NUM_PURCHASE_ORDER)) return BadRequest("Indique el cliente y la purchase order.");
        var r = await _service.SetAsync(dto, GetCodUsuario(), GetEstacion());
        return r.Success ? Ok(r) : BadRequest(r);
    }
}
