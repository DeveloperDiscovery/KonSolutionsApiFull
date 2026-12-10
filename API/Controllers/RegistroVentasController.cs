using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;

namespace KonSolutionsApi.API.Controllers;

/// <summary>Registro de Ventas (Comercial/RegistroVentas): los comprobantes EMITIDOS (factura, boleta...) de la clase de operacion VNTAS, sobre FINANZAS.COMPROBANTES_PAGO.
/// Nacen en borrador, se editan (cabecera y lineas) y se EMITEN (se les asigna serie y correlativo). Un comprobante emitido ya no se edita: se anula.
/// Permisos (por verbo): GET consulta; POST crea y guarda lineas; PUT modifica, emite y anula; DELETE borra borradores y lineas.</summary>
[Authorize]
[Route("api/v1/comercial/registro-ventas")]
[ExigePermiso("COMERCIAL.REGISTRO_VENTAS")]
public class RegistroVentasController : BaseController
{
    private readonly IRegistroVentasService _service;
    private readonly IRegistroVentasXmlService _xml;
    private readonly IRegistroVentasSunatService _sunat;
    public RegistroVentasController(IRegistroVentasService service, IRegistroVentasXmlService xml, IRegistroVentasSunatService sunat) { _service = service; _xml = xml; _sunat = sunat; }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] RegistroVentaSearchDto dto)
    { var r = await _service.SearchAsync(dto); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}")]
    public async Task<IActionResult> GetById(decimal NUM_REGISTRO)
    { var r = await _service.GetByIdAsync(NUM_REGISTRO); return r.Success ? Ok(r) : NotFound(r); }

    /// <summary>Tipos de operacion y de comprobante (solo emision propia), monedas, formas y condiciones de pago, series de las sucursales y estados, en un solo viaje.</summary>
    [HttpGet("loadcombos")]
    public async Task<IActionResult> Loadcombos()
    { var r = await _service.LoadcombosAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Busca clientes (por nombre o documento, desde 2 letras) para el comprobante, sin depender del permiso de la pantalla de entidades.</summary>
    [HttpGet("clientes")]
    public async Task<IActionResult> Clientes([FromQuery] string search)
    { var r = await _service.BuscarClientesAsync(search); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("productos")]
    public async Task<IActionResult> Productos([FromQuery] string search)
    { var r = await _service.BuscarProductosAsync(search); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Crea (NUM_REGISTRO vacio o 0) o modifica el borrador. Devuelve el NUM_REGISTRO.</summary>
    [HttpPost]
    public async Task<IActionResult> Insert([FromBody] RegistroVentaGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      dto.NUM_REGISTRO = 0;
      var r = await _service.GuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] RegistroVentaGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      if ((dto.NUM_REGISTRO ?? 0) == 0) return BadRequest("Indica el comprobante.");
      var r = await _service.GuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_REGISTRO:decimal}")]
    public async Task<IActionResult> Delete(decimal NUM_REGISTRO)
    { var r = await _service.EliminarAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    // guias de remision (movimientos de almacen de salida) del cliente
    [HttpGet("{NUM_REGISTRO:decimal}/guias")]
    public async Task<IActionResult> Guias(decimal NUM_REGISTRO) { var r = await _service.GuiasAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}/guias/{NUM_MOVIMIENTO_ALMACEN:decimal}/lineas")]
    public async Task<IActionResult> GuiaLineas(decimal NUM_REGISTRO, decimal NUM_MOVIMIENTO_ALMACEN) { var r = await _service.GuiaLineasAsync(NUM_REGISTRO, NUM_MOVIMIENTO_ALMACEN); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{NUM_REGISTRO:decimal}/guias/lineas")]
    public async Task<IActionResult> GuiaTraer(decimal NUM_REGISTRO, [FromBody] RegistroVentaGuiaTraerDto dto)
    { var r = await _service.GuiaTraerAsync(NUM_REGISTRO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    // pedidos asociados (mismo esquema que las ordenes del Registro de Compras)
    [HttpGet("{NUM_REGISTRO:decimal}/pedidos")]
    public async Task<IActionResult> Pedidos(decimal NUM_REGISTRO) { var r = await _service.PedidosAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}/pedidos/disponibles")]
    public async Task<IActionResult> PedidosDisponibles(decimal NUM_REGISTRO) { var r = await _service.PedidosDisponiblesAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}/pedidos/lineas")]
    public async Task<IActionResult> PedidosLineas(decimal NUM_REGISTRO) { var r = await _service.PedidosLineasAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{NUM_REGISTRO:decimal}/pedidos")]
    public async Task<IActionResult> PedidoAsociar(decimal NUM_REGISTRO, [FromBody] RegistroVentaPedidoAsociarDto dto)
    { var r = await _service.PedidoAsociarAsync(NUM_REGISTRO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpDelete("{NUM_REGISTRO:decimal}/pedidos/{codClaseOperacion}/{codTipoOperacion}/{numPedidoComercial:decimal}")]
    public async Task<IActionResult> PedidoDesasociar(decimal NUM_REGISTRO, string codClaseOperacion, string codTipoOperacion, decimal numPedidoComercial)
    { var r = await _service.PedidoDesasociarAsync(NUM_REGISTRO, codClaseOperacion, codTipoOperacion, numPedidoComercial); return r.Success ? Ok(r) : BadRequest(r); }

    // anticipos: comprobantes de un tipo de operacion de anticipo (emitidos o aceptados) que se aplican por su monto total a la factura
    [HttpGet("{NUM_REGISTRO:decimal}/anticipos")]
    public async Task<IActionResult> Anticipos(decimal NUM_REGISTRO) { var r = await _service.AnticiposAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}/anticipos/disponibles")]
    public async Task<IActionResult> AnticiposDisponibles(decimal NUM_REGISTRO) { var r = await _service.AnticiposDisponiblesAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("{NUM_REGISTRO:decimal}/anticipos/{NUM_REGISTRO_ANTICIPO:decimal}")]
    public async Task<IActionResult> AnticipoAsociar(decimal NUM_REGISTRO, decimal NUM_REGISTRO_ANTICIPO)
    { var r = await _service.AnticipoAsociarAsync(NUM_REGISTRO, NUM_REGISTRO_ANTICIPO, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpDelete("{NUM_REGISTRO:decimal}/anticipos/{NUM_REGISTRO_ANTICIPO:decimal}")]
    public async Task<IActionResult> AnticipoQuitar(decimal NUM_REGISTRO, decimal NUM_REGISTRO_ANTICIPO)
    { var r = await _service.AnticipoQuitarAsync(NUM_REGISTRO, NUM_REGISTRO_ANTICIPO); return r.Success ? Ok(r) : BadRequest(r); }

    // factura afectada de las notas de credito y de debito
    [HttpGet("{NUM_REGISTRO:decimal}/factura-afectada/disponibles")]
    public async Task<IActionResult> FacturasAfectables(decimal NUM_REGISTRO) { var r = await _service.FacturasAfectablesAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("{NUM_REGISTRO:decimal}/factura-afectada")]
    public async Task<IActionResult> FacturaAfectadaAsociar(decimal NUM_REGISTRO, [FromBody] RegistroVentaFacturaAfectadaDto dto)
    { var r = await _service.FacturaAfectadaAsociarAsync(NUM_REGISTRO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_REGISTRO:decimal}/factura-afectada")]
    public async Task<IActionResult> FacturaAfectadaQuitar(decimal NUM_REGISTRO) { var r = await _service.FacturaAfectadaQuitarAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    // lineas
    [HttpPost("lineas")]
    public async Task<IActionResult> InsertLinea([FromBody] RegistroVentaLineaGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      dto.NUM_SECUENCIA = 0;
      var r = await _service.GuardarLineaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut("lineas")]
    public async Task<IActionResult> UpdateLinea([FromBody] RegistroVentaLineaGuardarDto dto)
    { if (!ModelState.IsValid) return BadRequest(ModelState);
      if ((dto.NUM_SECUENCIA ?? 0) == 0) return BadRequest("Indica la linea.");
      var r = await _service.GuardarLineaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpDelete("{NUM_REGISTRO:decimal}/lineas/{NUM_SECUENCIA:int}")]
    public async Task<IActionResult> DeleteLinea(decimal NUM_REGISTRO, int NUM_SECUENCIA)
    { var r = await _service.EliminarLineaAsync(NUM_REGISTRO, NUM_SECUENCIA); return r.Success ? Ok(r) : BadRequest(r); }

    // origen y notas
    /// <summary>Crea el borrador de un comprobante desde un PEDIDO DE VENTA (PEDBN) con las lineas pendientes de facturar. Devuelve el NUM_REGISTRO.</summary>
    [HttpPost("desde-pedido")]
    public async Task<IActionResult> DesdePedido([FromBody] RegistroVentaDesdePedidoDto dto)
    { var r = await _service.DesdePedidoAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Crea el borrador de una nota de credito (07) o debito (08) sobre un comprobante emitido o aceptado. Devuelve el NUM_REGISTRO de la nota.</summary>
    [HttpPost("{NUM_REGISTRO:decimal}/nota")]
    public async Task<IActionResult> CrearNota(decimal NUM_REGISTRO, [FromBody] RegistroVentaNotaDto dto)
    { var r = await _service.CrearNotaAsync(NUM_REGISTRO, dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    // acciones
    /// <summary>Emite el borrador: asigna serie y correlativo (serie solo si la sucursal tiene varias). Devuelve el numero (serie-correlativo).</summary>
    [HttpPut("{NUM_REGISTRO:decimal}/emitir")]
    public async Task<IActionResult> Emitir(decimal NUM_REGISTRO, [FromBody] RegistroVentaEmitirDto? dto)
    { var r = await _service.EmitirAsync(NUM_REGISTRO, dto?.NUM_SERIE_COMPROBANTE, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Genera, firma (con el certificado de la configuracion de emision electronica) y guarda el XML UBL 2.1 del comprobante emitido. Devuelve nombre de archivo, hash y total.</summary>
    [HttpPut("{NUM_REGISTRO:decimal}/generar-xml")]
    public async Task<IActionResult> GenerarXml(decimal NUM_REGISTRO)
    { var r = await _xml.GenerarAsync(NUM_REGISTRO, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Descarga el XML firmado guardado.</summary>
    [HttpGet("{NUM_REGISTRO:decimal}/xml")]
    public async Task<IActionResult> LeerXml(decimal NUM_REGISTRO)
    { var r = await _xml.LeerAsync(NUM_REGISTRO);
      if (!r.Success || r.Data is null) return NotFound(r);
      return File(System.Text.Encoding.UTF8.GetBytes(r.Data.XML), "application/xml", r.Data.NOMBRE_ARCHIVO); }

    // ───────── SUNAT ─────────
    /// <summary>Envia a SUNAT una factura o una nota sobre factura (las boletas van por resumen diario). Devuelve ACE / REC / ERR con el codigo y la descripcion de SUNAT.</summary>
    [HttpPut("{NUM_REGISTRO:decimal}/enviar-sunat")]
    public async Task<IActionResult> EnviarSunat(decimal NUM_REGISTRO)
    { var r = await _sunat.EnviarComprobanteAsync(NUM_REGISTRO, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("{NUM_REGISTRO:decimal}/envios-sunat")]
    public async Task<IActionResult> EnviosSunat(decimal NUM_REGISTRO)
    { var r = await _sunat.EnviosAsync(NUM_REGISTRO); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Descarga el CDR (constancia de recepcion) de SUNAT.</summary>
    [HttpGet("{NUM_REGISTRO:decimal}/cdr")]
    public async Task<IActionResult> Cdr(decimal NUM_REGISTRO)
    { var r = await _sunat.CdrAsync(NUM_REGISTRO); return r.Success && r.Data is not null ? File(r.Data, "application/zip", $"R-{NUM_REGISTRO}.zip") : NotFound(r); }

    /// <summary>Representacion impresa en PDF con codigo QR.</summary>
    [HttpGet("{NUM_REGISTRO:decimal}/pdf")]
    public async Task<IActionResult> Pdf(decimal NUM_REGISTRO)
    { var r = await _sunat.PdfAsync(NUM_REGISTRO); return r.Success && r.Data is not null ? File(r.Data, "application/pdf", $"comprobante-{NUM_REGISTRO}.pdf") : BadRequest(r); }

    /// <summary>Resumenes diarios (RC) y comunicaciones de baja (RA).</summary>
    [HttpGet("resumenes")]
    public async Task<IActionResult> Resumenes([FromQuery] string? tipo, [FromQuery] string? estado)
    { var r = await _sunat.ResumenesAsync(tipo, estado); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Arma un lote: RC = boletas (y notas de boletas) de la fecha; RA = facturas anuladas que SUNAT ya habia aceptado. Devuelve el NUM_RESUMEN.</summary>
    [HttpPost("resumenes")]
    public async Task<IActionResult> CrearResumen([FromBody] ResumenCrearDto dto)
    { var r = await _sunat.CrearResumenAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut("resumenes/{NUM_RESUMEN:int}/enviar")]
    public async Task<IActionResult> EnviarResumen(int NUM_RESUMEN)
    { var r = await _sunat.EnviarResumenAsync(NUM_RESUMEN, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("resumenes/{NUM_RESUMEN:int}/consultar")]
    public async Task<IActionResult> ConsultarResumen(int NUM_RESUMEN)
    { var r = await _sunat.ConsultarResumenAsync(NUM_RESUMEN, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("resumenes/{NUM_RESUMEN:int}/xml")]
    public async Task<IActionResult> ResumenXml(int NUM_RESUMEN)
    { var r = await _sunat.ResumenXmlAsync(NUM_RESUMEN); return r.Success ? File(System.Text.Encoding.UTF8.GetBytes(r.Data.Xml), "application/xml", r.Data.Nombre) : BadRequest(r); }

    [HttpPut("{NUM_REGISTRO:decimal}/anular")]
    public async Task<IActionResult> Anular(decimal NUM_REGISTRO, [FromBody] RegistroVentaAnularDto dto)
    { var r = await _service.AnularAsync(NUM_REGISTRO, dto.DES_JUSTIFICACION, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }
}
