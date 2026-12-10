using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Finanzas;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Rendición de cuentas (script 360): se entrega un monto (efectivo, cheque o transferencia) a una persona con su centro de costo y proyecto; rinde con facturas, boletas y recibos por honorarios (entran al Registro de Compras) y se liquida (devolucion o reembolso).</summary>
[Authorize]
[Route("api/v1/finanzas/rendicion-cuentas-gestion")]
[ExigePermiso("FINANZAS.RENDICION_CUENTAS")]
public class RendicionCuentasGestionController : BaseController
{
    private readonly IRendicionCuentasGestionService _service;
    public RendicionCuentasGestionController(IRendicionCuentasGestionService service) => _service = service;

    /// <summary>Busca proveedores entre las entidades registradas (RUC o nombre), igual que el cliente del POS.</summary>
    [HttpGet("proveedores")]
    public async Task<IActionResult> ProveedoresBuscar([FromQuery] string? buscar) { var r = await _service.ProveedoresBuscarAsync(buscar ?? ""); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Registra un proveedor nuevo (RUC + razón social) como el cliente nuevo del POS; queda como entidad PROVEEDOR.</summary>
    [HttpPost("proveedores")]
    public async Task<IActionResult> ProveedorGuardar([FromBody] KonSolutionsApi.Domain.Models.Comercial.PosClienteGuardarDto dto) { var r = await _service.ProveedorGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpGet("combos")]
    public async Task<IActionResult> Combos() { var r = await _service.CombosAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Las rendiciones (con filtros) y sus comprobantes.</summary>
    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? estado, [FromQuery] decimal? entidad) { var r = await _service.ListarAsync(desde, hasta, estado, entidad); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Operaciones de caja o bancos de tipo rendicion que aun no estan en una rendicion. Sin tipoSaldo: las entregas; con D las devoluciones (ingresos) y con R los reembolsos (egresos) de la persona.</summary>
    [HttpGet("operaciones-disponibles")]
    public async Task<IActionResult> OperacionesDisponibles([FromQuery] decimal? persona, [FromQuery] string? tipoSaldo) { var r = await _service.OperacionesDisponiblesAsync(persona, tipoSaldo); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Abre la rendicion sobre una operacion de entrega ya registrada en Caja y Bancos (la persona y el monto salen de la operacion). Devuelve su numero.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] RendCtaCrearDto dto) { var r = await _service.CrearAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Registra un comprobante de la rendicion: entra al Registro de Compras (salvo una boleta sin RUC) con el centro de costo y el proyecto de la rendicion.</summary>
    [HttpPost("{numRendicion:int}/comprobantes")]
    public async Task<IActionResult> ComprobanteAgregar(int numRendicion, [FromBody] RendCtaComprobanteDto dto) { var r = await _service.ComprobanteAgregarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Declara un gasto SIN comprobante (movilidad, pasajes, taxi...) en la rendicion: valida los topes por gasto, por persona y periodo y por rendicion.</summary>
    [HttpPost("{numRendicion:int}/sin-comprobante")]
    public async Task<IActionResult> SinComprobanteAgregar(int numRendicion, [FromBody] RendCtaSinCompDto dto) { var r = await _service.SinComprobanteAgregarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Los topes de los gastos sin comprobante y sus conceptos.</summary>
    [HttpGet("sin-comprobante/config")]
    public async Task<IActionResult> SinCompConfig() { var r = await _service.SinCompConfigAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Guarda los topes y los conceptos (un tope vacio es sin tope).</summary>
    [HttpPut("sin-comprobante/config")]
    public async Task<IActionResult> SinCompConfigGuardar([FromBody] RendSinCompConfig dto) { var r = await _service.SinCompConfigGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Sube una o varias imagenes (JPG, PNG, WEBP o GIF, hasta 8 MB cada una) del comprobante; se pueden subir despues de registrarlo, mientras la rendicion no este anulada.</summary>
    [HttpPost("{numRendicion:int}/comprobantes/{numSecuencia:int}/imagenes")]
    [RequestSizeLimit(40_000_000)]
    public async Task<IActionResult> ImagenesAgregar(int numRendicion, int numSecuencia, [FromForm] List<IFormFile> archivos)
    {
        if (archivos is null || archivos.Count == 0) return BadRequest(ApiResponse<int>.Fail("Elige al menos una imagen."));
        var ids = new List<int>();
        foreach (var a in archivos)
        {
            using var ms = new MemoryStream(); await a.CopyToAsync(ms);
            var r = await _service.ImagenAgregarAsync(numRendicion, numSecuencia, a.FileName, a.ContentType ?? "", ms.ToArray(), GetCodUsuario(), GetEstacion());
            if (!r.Success) return BadRequest(r); ids.Add(r.Data);
        }
        return StatusCode(201, ApiResponse<List<int>>.Ok(ids));
    }

    /// <summary>Las imagenes de una rendicion (sin el archivo), por comprobante.</summary>
    [HttpGet("{numRendicion:int}/imagenes")]
    public async Task<IActionResult> Imagenes(int numRendicion) { var r = await _service.ImagenesAsync(numRendicion); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("imagenes/{numImagen:int}")]
    public async Task<IActionResult> Imagen(int numImagen) { var i = await _service.ImagenAsync(numImagen); return i is null ? NotFound() : File(i.Value.Archivo, i.Value.Tipo, i.Value.Nombre); }

    /// <summary>Las compras ya registradas que se pueden asociar a una rendicion.</summary>
    [HttpGet("compras-disponibles")]
    public async Task<IActionResult> ComprasDisponibles([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? search) { var r = await _service.ComprasDisponiblesAsync(desde, hasta, search); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{numRendicion:int}/asociar")]
    public async Task<IActionResult> CompraAsociar(int numRendicion, [FromBody] RendCtaAsociarDto dto) { var r = await _service.CompraAsociarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Quita un comprobante: si se registro desde la rendicion su compra se anula; si se asocio, solo se desasocia.</summary>
    [HttpDelete("{numRendicion:int}/comprobantes/{numSecuencia:int}")]
    public async Task<IActionResult> ComprobanteQuitar(int numRendicion, int numSecuencia) { var r = await _service.ComprobanteQuitarAsync(numRendicion, numSecuencia, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Liquida: fondo menos rendido. Si sobra, la persona lo devuelve a la caja elegida (ingreso); si faltaba, se le reembolsa desde esa caja (egreso).</summary>
    [HttpPost("{numRendicion:int}/liquidar")]
    public async Task<IActionResult> Liquidar(int numRendicion, [FromBody] RendCtaLiquidarDto dto) { var r = await _service.LiquidarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Anula una rendicion abierta y sin comprobantes: la entrega del fondo se anula.</summary>
    /// <summary>Cambia centro de costo, proyecto, fecha límite, motivo y observaciones de una rendición abierta sin comprobantes.</summary>
    [HttpPut("{numRendicion:int}")]
    public async Task<IActionResult> Modificar(int numRendicion, [FromBody] RendCtaModificarDto dto) { var r = await _service.ModificarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Suma una operación de caja o bancos más como fondo de la rendición abierta.</summary>
    [HttpPost("{numRendicion:int}/fondos")]
    public async Task<IActionResult> FondoAgregar(int numRendicion, [FromBody] RendCtaFondoDto dto) { var r = await _service.FondoAgregarAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Quita un fondo (queda al menos uno).</summary>
    [HttpDelete("{numRendicion:int}/fondos/{numOperacion:decimal}")]
    public async Task<IActionResult> FondoQuitar(int numRendicion, decimal numOperacion) { var r = await _service.FondoQuitarAsync(numRendicion, numOperacion, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Aprueba un comprobante (1 a 1); cuando todos están aprobados la cabecera queda aprobada.</summary>
    [HttpPost("{numRendicion:int}/comprobantes/{numSecuencia:int}/aprobar")]
    public async Task<IActionResult> ComprobanteAprobar(int numRendicion, int numSecuencia) { var r = await _service.ComprobanteAprobarAsync(numRendicion, numSecuencia, true, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Desaprueba un comprobante: vuelve a pendiente y la cabecera, si estaba aprobada, vuelve a abierta.</summary>
    [HttpPost("{numRendicion:int}/comprobantes/{numSecuencia:int}/desaprobar")]
    public async Task<IActionResult> ComprobanteDesaprobar(int numRendicion, int numSecuencia) { var r = await _service.ComprobanteAprobarAsync(numRendicion, numSecuencia, false, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{numRendicion:int}/anular")]
    public async Task<IActionResult> Anular(int numRendicion, [FromBody] RendCtaAnularDto dto) { var r = await _service.AnularAsync(numRendicion, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
