using Microsoft.AspNetCore.Authorization;
using KonSolutionsApi.API.Filters;
using Microsoft.AspNetCore.Mvc;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Common;

namespace KonSolutionsApi.API.Controllers;

/// <summary>POS restaurante: plano de mesas, carta, cuenta de la mesa y comandas. La mesa se abre con la primera comanda. Comparte el permiso de los pedidos comerciales (la cuenta es un pedido PEDBN).</summary>
[Authorize]
[Route("api/v1/comercial/pos")]
[ExigePermiso("COMERCIAL.PEDIDOS_COMERCIALES")]
public class PosController : BaseController
{
    private readonly IPosService _service;
    private readonly KonSolutionsApi.Application.Services.PosSunatService _sunat;
    public PosController(IPosService service, KonSolutionsApi.Application.Services.PosSunatService sunat) { _service = service; _sunat = sunat; }

    /// <summary>Quien soy en el POS: cajero programado (con su caja, serie y zona) o el motivo por el que no puedo entrar.</summary>
    [HttpGet("sesion")]
    public async Task<IActionResult> Sesion() { var r = await _service.SesionAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Abre la caja programada del cajero con el saldo con el que arranca; recién después se puede vender.</summary>
    [HttpPost("caja/apertura")]
    public async Task<IActionResult> AperturarCaja([FromBody] PosAperturaCajaDto dto) { var r = await _service.AperturarCajaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Lo que dice el sistema para el turno del cajero (efectivo esperado y total por medio de pago).</summary>
    [HttpGet("caja/arqueo")]
    public async Task<IActionResult> Arqueo() { var r = await _service.ArqueoAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    // ───── Facturacion: envio a SUNAT (mismo motor del Registro de Ventas; solo los comprobantes del turno del cajero) ─────
    /// <summary>Envia a SUNAT una factura (o nota sobre factura) del turno. Devuelve ACE / REC / ERR con el codigo y la descripcion de SUNAT.</summary>
    [HttpPost("facturacion/{numRegistro:decimal}/enviar-sunat")]
    public async Task<IActionResult> EnviarSunat(decimal numRegistro) { var r = await _sunat.EnviarAsync(GetCodUsuario(), numRegistro, GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Envia a SUNAT todas las facturas del turno que aun no estan aceptadas.</summary>
    [HttpPost("facturacion/enviar-pendientes-sunat")]
    public async Task<IActionResult> EnviarPendientesSunat() { var r = await _sunat.EnviarPendientesAsync(GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Arma y envia el resumen diario (RC) de las boletas de hoy.</summary>
    [HttpPost("facturacion/resumen-boletas")]
    public async Task<IActionResult> ResumenBoletas() { var r = await _sunat.EnviarResumenBoletasAsync(GetCodUsuario(), DateTime.Today, GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("facturacion/resumen-boletas/{numResumen:int}/consultar")]
    public async Task<IActionResult> ConsultarResumenBoletas(int numResumen) { var r = await _sunat.ConsultarResumenAsync(numResumen, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("facturacion/{numRegistro:decimal}/cdr")]
    public async Task<IActionResult> CdrComprobante(decimal numRegistro) { var r = await _sunat.CdrAsync(GetCodUsuario(), numRegistro); return r.Success && r.Data is not null ? File(r.Data, "application/zip", $"R-{numRegistro}.zip") : NotFound(r); }

    [HttpGet("facturacion/{numRegistro:decimal}/pdf")]
    public async Task<IActionResult> PdfComprobante(decimal numRegistro) { var r = await _sunat.PdfAsync(GetCodUsuario(), numRegistro); return r.Success && r.Data is not null ? File(r.Data, "application/pdf", $"comprobante-{numRegistro}.pdf") : BadRequest(r); }

    /// <summary>Envio de efectivo: lo que hay en la caja, las cajas y cuentas destino, lo que esta por recibir y los movimientos recientes.</summary>
    [HttpGet("caja/envios")]
    public async Task<IActionResult> EnvioDatos() { var r = await _service.EnvioDatosAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Envia efectivo a otra caja (queda en transito hasta que la confirme) o lo deposita en una cuenta de la empresa. El motivo es obligatorio.</summary>
    [HttpPost("caja/envios")]
    public async Task<IActionResult> EnviarEfectivo([FromBody] PosEnvioDto dto) { var r = await _service.EnviarEfectivoAsync(GetCodUsuario(), dto, GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>La caja destino confirma la recepcion: el efectivo entra a su caja.</summary>
    [HttpPost("caja/envios/{numEnvio:int}/confirmar")]
    public async Task<IActionResult> ConfirmarEnvio(int numEnvio) { var r = await _service.ConfirmarEnvioAsync(GetCodUsuario(), numEnvio, GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La caja destino rechaza (o la origen anula) un envio en transito: el efectivo vuelve a la caja origen. Pide motivo.</summary>
    [HttpPost("caja/envios/{numEnvio:int}/rechazar")]
    public async Task<IActionResult> RechazarEnvio(int numEnvio, [FromBody] PosEnvioRespuestaDto dto) { var r = await _service.RechazarEnvioAsync(GetCodUsuario(), numEnvio, dto.DES_MOTIVO ?? "", GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cierra la caja con el efectivo contado; sin cuentas abiertas y con motivo si hay diferencia.</summary>
    [HttpPost("caja/cierre")]
    public async Task<IActionResult> CerrarCaja([FromBody] PosCierreCajaDto dto) { var r = await _service.CerrarCajaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Un arqueo guardado (para consultarlo o imprimirlo).</summary>
    [HttpGet("caja/arqueo/{numArqueo:int}")]
    public async Task<IActionResult> ArqueoGuardado(int numArqueo) { var r = await _service.ArqueoGuardadoAsync(numArqueo); return r.Success ? Ok(r) : NotFound(r); }

    [HttpGet("mesas")]
    public async Task<IActionResult> Mesas() { var r = await _service.MesasAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>El plano de la zona del cajero (imagen y medidas) para dibujar las mesas.</summary>
    [HttpGet("plano")]
    public async Task<IActionResult> Plano() { var r = await _service.PlanoAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Lo que lleva cada mesa con cuenta abierta en la zona del cajero (para la ficha al pasar el mouse).</summary>
    [HttpGet("contenido")]
    public async Task<IActionResult> Contenido() { var r = await _service.ContenidoAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La foto de un producto: sale de la carpeta de imagenes de productos de la configuracion general; el archivo se llama como el codigo del producto.</summary>
    [HttpGet("imagen/{codigo}")]
    public async Task<IActionResult> Imagen(string codigo)
    {
        var img = await _service.ImagenAsync(codigo);
        if (img is null) return NotFound();
        Response.Headers.CacheControl = "private, max-age=3600";
        return File(img.Bytes, img.ContentType, new DateTimeOffset(img.Modificado, TimeSpan.Zero), new Microsoft.Net.Http.Headers.EntityTagHeaderValue($"\"{img.Modificado.Ticks:x}\""));
    }

    [HttpGet("carta")]
    public async Task<IActionResult> Carta([FromQuery] short? mesa) { var r = await _service.CartaAsync(GetCodUsuario(), mesa); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Las familias de la carta con su imagen y colores (los filtros de la carta).</summary>
    [HttpGet("familias")]
    public async Task<IActionResult> Familias([FromQuery] short? mesa) { var r = await _service.FamiliasVistaAsync(GetCodUsuario(), mesa); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("cuenta/{mesa:int}")]
    public async Task<IActionResult> Cuenta(short mesa) { var r = await _service.CuentaAsync(GetCodUsuario(), mesa); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cambia la cantidad de personas de la cuenta abierta de la mesa (minimo 1).</summary>
    [HttpPut("cuenta/{mesa:int}/personas")]
    public async Task<IActionResult> Personas(short mesa, [FromBody] PosPersonasDto dto)
    { var r = await _service.PersonasAsync(mesa, dto.CAN_PERSONAS, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Envia a la estacion las lineas pendientes (PEN) de la cuenta de la mesa. Devuelve cuantas.</summary>
    [HttpPut("cuenta/{mesa:int}/enviar-pendientes")]
    public async Task<IActionResult> EnviarPendientes(short mesa)
    { var r = await _service.EnviarPendientesAsync(mesa, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPost("comanda")]
    public async Task<IActionResult> Comanda([FromBody] PosComandaDto dto)
    { var r = await _service.ComandaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut("linea/anular")]
    public async Task<IActionResult> Anular([FromBody] PosLineaAnularDto dto)
    { var r = await _service.AnularLineaAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Composicion de los combos de la carta (para la ficha al pasar el mouse).</summary>
    [HttpGet("combos")]
    public async Task<IActionResult> Combos([FromQuery] short? mesa = null) { var r = await _service.CombosAsync(GetCodUsuario(), mesa); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Productos por los que se puede cambiar cada componente cambiable (FLG_CAMBIO) de los combos de la carta.</summary>
    [HttpGet("combo-cambios")]
    public async Task<IActionResult> ComboCambios([FromQuery] short? mesa = null) { var r = await _service.ComboCambiosAsync(GetCodUsuario(), mesa); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cambia (o quita) los cambios de una linea de combo ya registrada y aun no servida.</summary>
    [HttpPut("linea/cambios")]
    public async Task<IActionResult> LineaCambios([FromBody] PosLineaCambiarDto dto) { var r = await _service.LineaCambiarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Lee un código de barras, SKU o etiqueta RFID y devuelve el plato de la carta (null si no se reconoce).</summary>
    [HttpGet("escanear")]
    public async Task<IActionResult> Escanear([FromQuery] string codigo, [FromQuery] short? mesa = null) { var r = await _service.EscanearAsync(GetCodUsuario(), codigo, mesa); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Opciones / adicionales que se ofrecen a cada plato de la carta de la mesa, con su grupo (minimo, maximo) y su recargo.</summary>
    [HttpGet("modificadores")]
    public async Task<IActionResult> Modificadores([FromQuery] short? mesa)
    { var r = await _service.ModificadoresAsync(mesa, GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Observaciones rapidas (botones de texto para la preparacion).</summary>
    [HttpGet("observaciones-rapidas")]
    public async Task<IActionResult> ObservacionesRapidas()
    { var r = await _service.ObservacionesRapidasAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cambia las opciones de una linea ya registrada (mientras no este servida ni anulada).</summary>
    [HttpPut("linea/modificadores")]
    public async Task<IActionResult> LineaModificadores([FromBody] PosLineaModificadoresDto dto)
    { var r = await _service.AplicarModificadoresAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Configuracion completa de modificadores (grupos, opciones, asignaciones, observaciones rapidas).</summary>
    [HttpGet("modificadores/config")]
    public async Task<IActionResult> ModConfig()
    { var r = await _service.ModConfigAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Reemplaza toda la configuracion de modificadores en una transaccion.</summary>
    [HttpPut("modificadores/config")]
    public async Task<IActionResult> ModConfigGuardar([FromBody] PosModConfig cfg)
    { var r = await _service.ModConfigGuardarAsync(cfg); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Tramos de la tarifa de delivery por distancia (sucursal vacia = tarifa general).</summary>
    [HttpGet("delivery/tarifas")]
    public async Task<IActionResult> DeliveryTarifas([FromQuery] string? sucursal) { var r = await _service.DeliveryTarifasAsync(sucursal); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Reemplaza los tramos de una sucursal (o la tarifa general) en una transaccion.</summary>
    [HttpPut("delivery/tarifas")]
    public async Task<IActionResult> DeliveryTarifasGuardar([FromBody] PosDeliveryTarifasDto dto) { var r = await _service.DeliveryTarifasGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La ubicacion de entrega grabada del pedido de delivery de la unidad, el origen (sucursal) y el factor de recorrido.</summary>
    [HttpGet("delivery/ubicacion/{unidad:int}")]
    public async Task<IActionResult> DeliveryUbicacion(short unidad) { var r = await _service.DeliveryUbicacionAsync(unidad); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Aplica el costo de delivery segun la distancia al pedido de una unidad de delivery.</summary>
    [HttpPut("delivery/aplicar")]
    public async Task<IActionResult> DeliveryAplicar([FromBody] PosDeliveryAplicarDto dto) { var r = await _service.DeliveryAplicarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>A que cuenta bancaria va cada forma de pago en cada sucursal.</summary>
    [HttpGet("formas-cuentas")]
    public async Task<IActionResult> FormasCuentas() { var r = await _service.FormasCuentasAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Las cuentas bancarias habilitadas para elegir.</summary>
    [HttpGet("formas-cuentas/cuentas")]
    public async Task<IActionResult> FormasCuentasCuentas() { var r = await _service.FormasCuentasCuentasAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Reemplaza todas las cuentas por forma de pago en una transaccion.</summary>
    [HttpPut("formas-cuentas")]
    public async Task<IActionResult> FormasCuentasGuardar([FromBody] List<PosFormaCuenta> filas) { var r = await _service.FormasCuentasGuardarAsync(filas, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Motivos para anular un pedido desde la estacion (los del tipo de motivo de Configuracion General > Restaurante; vacio si no hay tipo configurado).</summary>
    [HttpGet("motivos-anulacion")]
    public async Task<IActionResult> MotivosAnulacion() { var r = await _service.MotivosAnulacionAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cargos, procesos, estados de la linea y lo que ve hoy cada cargo.</summary>
    [HttpGet("cargos-estados")]
    public async Task<IActionResult> CargosEstados()
    { var r = await _service.CargosEstadosConfigAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Reemplaza que procesos y estados ve cada cargo.</summary>
    [HttpPut("cargos-estados")]
    public async Task<IActionResult> CargosEstadosGuardar([FromBody] List<PosCargoEstadoAsignacion> asignaciones)
    { var r = await _service.CargosEstadosGuardarAsync(asignaciones, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Descuento manual de una linea o de toda la cuenta (P = %, M = monto, Q = quitar). Pasado el limite pide autorizacion de un supervisor (ESTADO = AUTORIZACION).</summary>
    [HttpPost("descuento")]
    public async Task<IActionResult> Descuento([FromBody] PosDescuentoDto dto)
    { var r = await _service.DescuentoAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Iconos de los tipos de unidad comercial (se muestran en cada unidad del POS).</summary>
    [HttpGet("tipos-unidad-iconos")]
    public async Task<IActionResult> TiposUnidadIconos() { var r = await _service.TiposUnidadIconosAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("formas-pago")]
    public async Task<IActionResult> FormasPago() { var r = await _service.FormasPagoAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Busca clientes por documento (empieza con) o por nombre (contiene); minimo 3 caracteres.</summary>
    [HttpGet("clientes")]
    public async Task<IActionResult> Clientes([FromQuery] string? buscar) { var r = await _service.BuscarClientesAsync(GetCodUsuario(), buscar ?? ""); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Registra al cliente (DNI, RUC...) para la boleta o la factura; si el documento ya existe devuelve a esa persona.</summary>
    [HttpPost("clientes")]
    public async Task<IActionResult> GuardarCliente([FromBody] PosClienteGuardarDto dto) { var r = await _service.GuardarClienteAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPost("cobro")]
    public async Task<IActionResult> Cobrar([FromBody] PosCobrarDto dto)
    { var r = await _service.CobrarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpPut("cobro/reabrir")]
    public async Task<IActionResult> ReabrirCobro([FromBody] PosCobroReabrirDto dto)
    { var r = await _service.ReabrirCobroAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Sub pestanas de Preparacion: los procesos (Cocina, Bar...) de las zonas del local.</summary>
    [HttpGet("preparacion/procesos")]
    public async Task<IActionResult> PreparacionProcesos() { var r = await _service.PreparacionProcesosAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Lineas enviadas / en preparacion / listas de un proceso. El paso de estado usa PUT linea/estado.</summary>
    [HttpGet("preparacion")]
    public async Task<IActionResult> Preparacion([FromQuery] string proceso) { var r = await _service.PreparacionAsync(GetCodUsuario(), proceso); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Mozos para la comanda: las personas programadas como mozo en la sucursal y el turno del cajero.</summary>
    [HttpGet("mozos")]
    public async Task<IActionResult> Mozos() { var r = await _service.MozosAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Tipos de medio de contacto del cliente que ofrece el POS (correo, celular, telefono fijo, whatsapp).</summary>
    [HttpGet("tipos-contacto")]
    public async Task<IActionResult> TiposContacto() { var r = await _service.TiposContactoAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Contactos (correo, celular...) del cliente, de COMERCIAL.ENTIDADES_TIPOS_MEDIO_CONTACTO.</summary>
    [HttpGet("clientes/{cod:decimal}/contactos")]
    public async Task<IActionResult> ClienteContactos(decimal cod) { var r = await _service.ClienteContactosAsync(cod); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Deja al cliente con esos contactos: agrega los nuevos y quita los de correo / telefono que ya no estan.</summary>
    [HttpPut("clientes/{cod:decimal}/contactos")]
    public async Task<IActionResult> ClienteContactosGuardar(decimal cod, [FromBody] PosContactosGuardarDto dto)
    { var r = await _service.ClienteContactosGuardarAsync(cod, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Estados de linea que ve el usuario en un proceso del tablero de preparacion (segun sus cargos y el proceso).</summary>
    [HttpGet("preparacion/estados")]
    public async Task<IActionResult> PreparacionEstados([FromQuery] string proceso) { var r = await _service.EstadosVisiblesAsync(GetCodUsuario(), proceso); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>El producto de servicio de la propina de mozo (Configuracion General > Restaurante).</summary>
    [HttpGet("propina")]
    public async Task<IActionResult> Propina() { var r = await _service.PropinaAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    // ===== distribucion de propinas =====
    /// <summary>Reglas del reparto: % fijo del mozo, % de la empresa, si el mozo participa del saldo y los cargos que participan con sus puntos o monto fijo.</summary>
    [HttpGet("propinas/reglas")]
    public async Task<IActionResult> PropinasReglas([FromQuery] string? sucursal) { var r = await _service.PropinasReglasAsync(sucursal); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Guarda las reglas de una sucursal (sin sucursal = las generales, que usan las sucursales sin reglas propias).</summary>
    [HttpPut("propinas/reglas")]
    public async Task<IActionResult> PropinasReglasGuardar([FromBody] PosPropReglas dto, [FromQuery] string? sucursal) { var r = await _service.PropinasReglasGuardarAsync(dto, GetCodUsuario(), GetEstacion(), sucursal); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La sucursal deja sus reglas propias y vuelve a usar las generales.</summary>
    [HttpDelete("propinas/reglas")]
    public async Task<IActionResult> PropinasReglasQuitar([FromQuery] string sucursal) { var r = await _service.PropinasReglasQuitarAsync(sucursal); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>El siguiente periodo por liquidar segun la periodicidad (libre, por turno, diaria, semanal o mensual) de las reglas de la sucursal del cajero.</summary>
    [HttpGet("propinas/periodo-sugerido")]
    public async Task<IActionResult> PropinasPeriodoSugerido([FromQuery] DateTime? hoy) { var r = await _service.PropinasPeriodoSugeridoAsync(GetCodUsuario(), hoy); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Cuanto recibe cada persona por las propinas aun sin liquidar del periodo (sin fechas = hoy).</summary>
    [HttpGet("propinas/vista-previa")]
    public async Task<IActionResult> PropinasVistaPrevia([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno) { var r = await _service.PropinasVistaPreviaAsync(GetCodUsuario(), desde, hasta, turno); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Liquida el periodo y entrega las propinas desde la caja del cajero (una salida de efectivo).</summary>
    [HttpPost("propinas/liquidar")]
    public async Task<IActionResult> PropinasLiquidar([FromBody] PosPropLiquidarDto dto) { var r = await _service.PropinasLiquidarAsync(GetCodUsuario(), dto, GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    [HttpGet("propinas/historial")]
    public async Task<IActionResult> PropinasHistorial([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] int? numLiquidacion) { var r = await _service.PropinasHistorialAsync(desde, hasta, numLiquidacion); return r.Success ? Ok(r) : BadRequest(r); }

    // ===== dashboard de caja por turno =====
    /// <summary>Los turnos de caja del rango (sin fechas = ultimos 7 dias) con ventas por medio de pago, propinas, gastos, envios y arqueo.</summary>
    [HttpGet("caja/turnos")]
    public async Task<IActionResult> CajaTurnos([FromQuery] string? sucursal, [FromQuery] string? caja, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno, [FromQuery] bool soloDiferencias = false)
    { var r = await _service.CajaTurnosAsync(new PosCajaTurnosFiltro { Sucursal = sucursal, Caja = caja, Desde = desde, Hasta = hasta, Turno = turno, SoloDiferencias = soloDiferencias }); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Un turno de caja: medios de pago, movimientos, arqueo, gastos y envios.</summary>
    [HttpGet("caja/turnos/detalle")]
    public async Task<IActionResult> CajaTurnoDetalle([FromQuery] string caja, [FromQuery] DateTime fecha, [FromQuery] string turno) { var r = await _service.CajaTurnoDetalleAsync(caja, fecha, turno); return r.Success ? Ok(r) : BadRequest(r); }

    // ===== gastos de caja con imagenes =====
    /// <summary>Categorias de gasto y su tope sin comprobante.</summary>
    [HttpGet("gastos/categorias")]
    public async Task<IActionResult> GastosCategorias() { var r = await _service.GastosCategoriasAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Solo un administrador cambia las categorias y los topes.</summary>
    [HttpPut("gastos/categorias")]
    public async Task<IActionResult> GastosCategoriasGuardar([FromBody] List<PosGastoCategoria> dto) { var r = await _service.GastosCategoriasGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Gastos de la caja del cajero desde su apertura; con fechas, los de todas las cajas.</summary>
    [HttpGet("gastos")]
    public async Task<IActionResult> Gastos([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] bool soloPendientes = false) { var r = await _service.GastosListarAsync(GetCodUsuario(), desde, hasta, soloPendientes); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Registra un gasto: sale del efectivo de la caja del cajero. Devuelve el numero del gasto para subirle las imagenes.</summary>
    [HttpPost("gastos")]
    public async Task<IActionResult> GastoRegistrar([FromBody] PosGastoDto dto) { var r = await _service.GastoRegistrarAsync(GetCodUsuario(), dto, GetEstacion()); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Sube una o varias imagenes (JPG, PNG, WEBP o GIF, hasta 8 MB cada una) del comprobante de un gasto.</summary>
    [HttpPost("gastos/{numGasto:int}/imagenes")]
    [RequestSizeLimit(40_000_000)]
    public async Task<IActionResult> GastoImagenes(int numGasto, [FromForm] List<IFormFile> archivos)
    {
        if (archivos is null || archivos.Count == 0) return BadRequest(ApiResponse<int>.Fail("Elige al menos una imagen."));
        var ids = new List<int>();
        foreach (var a in archivos)
        {
            using var ms = new MemoryStream(); await a.CopyToAsync(ms);
            var r = await _service.GastoImagenAgregarAsync(numGasto, a.FileName, a.ContentType ?? "", ms.ToArray(), GetCodUsuario(), GetEstacion());
            if (!r.Success) return BadRequest(r); ids.Add(r.Data);
        }
        return StatusCode(201, ApiResponse<List<int>>.Ok(ids));
    }

    [HttpGet("gastos/imagenes/{numImagen:int}")]
    public async Task<IActionResult> GastoImagen(int numImagen) { var i = await _service.GastoImagenAsync(numImagen); return i is null ? NotFound() : File(i.Value.Archivo, i.Value.Tipo, i.Value.Nombre); }

    /// <summary>Anula un gasto (solo un administrador, que puede autorizar con su usuario y clave): el efectivo vuelve a la caja.</summary>
    [HttpPost("gastos/{numGasto:int}/anular")]
    public async Task<IActionResult> GastoAnular(int numGasto, [FromBody] PosGastoAnularDto dto) { var r = await _service.GastoAnularAsync(numGasto, dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La operacion de compra (clase + tipo) de compras y de servicios de la configuracion general, con la tasa de IGV de su formulacion.</summary>
    [HttpGet("gastos/operaciones")]
    public async Task<IActionResult> GastosOperaciones([FromQuery] DateTime? fecha) { var r = await _service.GastosOperacionesAsync(fecha); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Tope por turno de cada caja (y el general "*") en compras y en servicios.</summary>
    [HttpGet("gastos/topes")]
    public async Task<IActionResult> GastosTopes() { var r = await _service.GastosTopesAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Solo un administrador cambia los topes por caja.</summary>
    [HttpPut("gastos/topes")]
    public async Task<IActionResult> GastosTopesGuardar([FromBody] List<PosGastoTope> dto) { var r = await _service.GastosTopesGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    // ===== rendicion de cuentas de los gastos de caja (solo administrador) =====
    /// <summary>Gastos pendientes de rendir, de una caja o de todas, en un rango de fechas. Dentro del POS solo un administrador; con porPermisos=true (la pantalla del menu) rinde quien tenga el permiso de la opcion.</summary>
    [HttpGet("rendiciones/pendientes")]
    public async Task<IActionResult> RendicionPendientes([FromQuery] string? caja, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionPendientesAsync(GetCodUsuario(), caja, desde, hasta, porPermisos); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Aprueba la rendicion de los gastos elegidos (de una sola caja): las facturas y boletas con RUC entran al Registro de Compras; los gastos sin comprobante llevan su documento de sustento.</summary>
    [HttpPost("rendiciones")]
    public async Task<IActionResult> RendicionAprobar([FromBody] PosRendicionAprobarDto dto, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionAprobarAsync(GetCodUsuario(), dto, GetEstacion(), porPermisos); return r.Success ? StatusCode(201, r) : BadRequest(r); }

    /// <summary>Rendiciones hechas y sus gastos.</summary>
    [HttpGet("rendiciones")]
    public async Task<IActionResult> Rendiciones([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionesAsync(GetCodUsuario(), desde, hasta, porPermisos); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Anula una rendicion: los gastos quedan libres y los comprobantes de compra creados se anulan.</summary>
    [HttpPost("rendiciones/{numRendicion:int}/anular")]
    public async Task<IActionResult> RendicionAnular(int numRendicion, [FromBody] PosRendicionAnularDto dto, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionAnularAsync(numRendicion, dto, GetCodUsuario(), GetEstacion(), porPermisos); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Aprueba un gasto de la rendición (1 a 1); con todos aprobados la rendición queda aprobada.</summary>
    [HttpPost("rendiciones/{numRendicion:int}/gastos/{numGasto:int}/aprobar")]
    public async Task<IActionResult> RendicionGastoAprobar(int numRendicion, int numGasto, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionGastoAprobarAsync(numRendicion, numGasto, true, GetCodUsuario(), GetEstacion(), porPermisos); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Desaprueba un gasto de la rendición: vuelve a pendiente y la rendición, si estaba aprobada, vuelve a abierta.</summary>
    [HttpPost("rendiciones/{numRendicion:int}/gastos/{numGasto:int}/desaprobar")]
    public async Task<IActionResult> RendicionGastoDesaprobar(int numRendicion, int numGasto, [FromQuery] bool porPermisos = false) { var r = await _service.RendicionGastoAprobarAsync(numRendicion, numGasto, false, GetCodUsuario(), GetEstacion(), porPermisos); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Ventas y propinas por mozo y por tipo de unidad comercial, por dia, turno y hora, contra el periodo anterior. Sin fechas = los ultimos 7 dias.</summary>
    [HttpGet("ventas-propinas")]
    public async Task<IActionResult> VentasPropinas([FromQuery] string? sucursal, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno, [FromQuery] int horDesde = 0, [FromQuery] int horHasta = 23,
        [FromQuery] string? moneda = null, [FromQuery] string? tipoUnidad = null, [FromQuery] decimal? mozo = null)
    { var r = await _service.VentasPropinasAsync(new PosVpFiltro { Sucursal = sucursal, Desde = desde, Hasta = hasta, Turno = turno, HorDesde = horDesde, HorHasta = horHasta, Moneda = moneda, TipoUnidad = tipoUnidad, Mozo = mozo }); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Productos vendidos por grupo, familia, subfamilia y producto, por dia, turno y hora, contra el periodo anterior. Sin fechas = los ultimos 7 dias.</summary>
    [HttpGet("productos-vendidos")]
    public async Task<IActionResult> ProductosVendidos([FromQuery] string? sucursal, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno, [FromQuery] int horDesde = 0, [FromQuery] int horHasta = 23,
        [FromQuery] string? moneda = null, [FromQuery] string? tipo = null, [FromQuery] string? grupo = null, [FromQuery] string? familia = null, [FromQuery] string? subfamilia = null)
    { var r = await _service.ProductosVendidosAsync(new PosProductosFiltro { Sucursal = sucursal, Desde = desde, Hasta = hasta, Turno = turno, HorDesde = horDesde, HorHasta = horHasta, Moneda = moneda, Tipo = tipo, Grupo = grupo, Familia = familia, Subfamilia = subfamilia }); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Dashboard de ventas: por dia y turno, hora, grupo/familia/subfamilia, forma de pago, mozo, propinas y tipo de pedido. Sin fechas = los ultimos 7 dias.</summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard([FromQuery] string? sucursal, [FromQuery] DateTime? desde, [FromQuery] DateTime? hasta, [FromQuery] string? turno, [FromQuery] string? moneda)
    { var r = await _service.DashboardAsync(sucursal, desde, hasta, turno, moneda); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Mantenimiento del billetaje: todas las denominaciones (activas o no) de la moneda, sin imagen.</summary>
    [HttpGet("billetaje/todos")]
    public async Task<IActionResult> BilletajeTodos([FromQuery] string? moneda) { var r = await _service.BilletajeTodosAsync(moneda); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>La imagen de una denominacion.</summary>
    [HttpGet("billetaje/imagen")]
    public async Task<IActionResult> BilletajeImagen([FromQuery] string moneda, [FromQuery] decimal denominacion) { var r = await _service.BilletajeImagenAsync(moneda, denominacion); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Crea o actualiza una denominacion del billetaje.</summary>
    [HttpPut("billetaje")]
    public async Task<IActionResult> BilletajeGuardar([FromBody] PosBilletajeGuardarDto dto) { var r = await _service.BilletajeGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Elimina una denominacion del billetaje.</summary>
    [HttpDelete("billetaje")]
    public async Task<IActionResult> BilletajeEliminar([FromQuery] string moneda, [FromQuery] decimal denominacion) { var r = await _service.BilletajeEliminarAsync(moneda, denominacion); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Billetaje de una moneda (por defecto PEN): los billetes y monedas que se usan en el efectivo.</summary>
    [HttpGet("billetaje")]
    public async Task<IActionResult> Billetaje([FromQuery] string? moneda) { var r = await _service.BilletajeAsync(moneda ?? "PEN"); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Familias de la carta sin proceso asociado.</summary>
    [HttpGet("preparacion/sin-proceso")]
    public async Task<IActionResult> FamiliasSinProceso() { var r = await _service.FamiliasSinProcesoAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Lo ya emitido y cobrado en el turno del cajero.</summary>
    [HttpGet("facturacion")]
    public async Task<IActionResult> Facturacion() { var r = await _service.FacturacionAsync(GetCodUsuario()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpGet("familias-carta")]
    public async Task<IActionResult> FamiliasCarta() { var r = await _service.FamiliasCartaAsync(); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Configura el tablero de un proceso: cada cuantos segundos se actualiza y desde cuantos minutos la espera pasa a ambar y a rojo.</summary>
    [HttpPut("preparacion/config")]
    public async Task<IActionResult> PreparacionConfig([FromBody] PosPreparacionConfigDto dto)
    { var r = await _service.PreparacionConfigGuardarAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Dividir la cuenta (algunas lineas o parte de una) o unirla (sin lineas = todas) con la de otra mesa del mismo local.</summary>
    [HttpPost("cuenta/mover")]
    public async Task<IActionResult> CuentaMover([FromBody] PosCuentaMoverDto dto)
    { var r = await _service.CuentaMoverAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    /// <summary>Agrega una observacion a una linea desde la estacion (la linea no puede estar servida ni anulada).</summary>
    [HttpPut("linea/observacion")]
    public async Task<IActionResult> LineaObservacion([FromBody] PosLineaObservacionDto dto)
    { var r = await _service.LineaObservacionAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

    [HttpPut("linea/estado")]
    public async Task<IActionResult> LineaEstado([FromBody] PosLineaEstadoDto dto)
    { var r = await _service.LineaEstadoAsync(dto, GetCodUsuario(), GetEstacion()); return r.Success ? Ok(r) : BadRequest(r); }

}
