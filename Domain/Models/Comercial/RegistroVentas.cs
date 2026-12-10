namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Una fila de la lista del Registro de Ventas (comprobantes emitidos, clase VNTAS).</summary>
public class RegistroVenta
{
    public decimal NUM_REGISTRO { get; set; }
    public string? COD_CLASE_OPERACION { get; set; }
    public string? COD_TIPO_OPERACION { get; set; }
    public string? DES_TIPO_OPERACION { get; set; }
    public decimal? COD_ENTIDAD { get; set; }
    public string? DES_ENTIDAD { get; set; }
    public string? NUM_DOCUMENTO_IDENTIDAD { get; set; }
    public decimal? NUM_SECUENCIA_DIRECCION { get; set; }
    public string? COD_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? DES_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? NUM_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_VENCIMIENTO { get; set; }
    public string? COD_SUCURSAL { get; set; }
    public string? COD_MONEDA { get; set; }
    public decimal? FAC_TIPO_CAMBIO { get; set; }
    public string? COD_FORMA_PAGO { get; set; }
    public string? COD_CONDICION_PAGO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public string? DES_OBSERVACION { get; set; }
    public decimal? NUM_PEDIDO_COMERCIAL { get; set; }
    public decimal? VAL_TOTAL { get; set; }
    public string? DES_JUSTIFICACION { get; set; }
    // la ficha que comparte con Compras
    public DateTime? FEC_RECEPCION { get; set; }
    public string? COD_CENTRO_COSTO_SOLICITANTE { get; set; }
    public string? COD_CENTRO_COSTO_DESTINO { get; set; }
    public int? COD_MOTIVO { get; set; }
    public int? NUM_PROYECTO { get; set; }
    public string? NUM_LOTE_CONTROL { get; set; }
    public string? COD_INCOTERM { get; set; }
    public int? COD_TIPO_DESCUENTO { get; set; }
    /// <summary>BOR borrador, EMI emitido, ACE aceptado por SUNAT, REC rechazado por SUNAT, ANU anulado.</summary>
    public short? COD_TIPO_ESTADO { get; set; }
    public short? COD_ESTADO { get; set; }
    public string COD_ESTADO_ALIAS { get; set; } = "BOR";
    public short? COD_TIPO_ESTADO_PAGO { get; set; }
    public short? COD_ESTADO_PAGO { get; set; }
    public string? COD_ESTADO_ALIAS_PAGO { get; set; }
    public string? DES_ESTADO_PAGO { get; set; }
    public string? DES_BACKCOLOR_PAGO { get; set; }
    public string? DES_FORECOLOR_PAGO { get; set; }
    public short? COD_TIPO_ESTADO_CONCILIACION { get; set; }
    public short? COD_ESTADO_CONCILIACION { get; set; }
    public string? COD_ESTADO_ALIAS_CONCILIACION { get; set; }
    public string? DES_ESTADO_CONCILIACION { get; set; }
    public string? DES_BACKCOLOR_CONCILIACION { get; set; }
    public string? DES_FORECOLOR_CONCILIACION { get; set; }
    public string? DES_ESTADO { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
    public DateTime? FEC_REGISTRO { get; set; }
}

public class RegistroVentaLinea
{
    public decimal NUM_REGISTRO { get; set; }
    public int NUM_SECUENCIA { get; set; }
    public string? COD_PRODUCTO { get; set; }
    public string? DES_PRODUCTO { get; set; }
    public string? DES_PRODUCTO_COMPROBANTE { get; set; }
    public decimal? CAN_PRODUCTO { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    public decimal? VAL_DESCUENTO { get; set; }
    public decimal? VAL_TOTAL { get; set; }
    public decimal? NUM_PEDIDO_COMERCIAL { get; set; }
    public int? NUM_SECUENCIA_PEDIDO_COMERCIAL { get; set; }
    public string? COD_CLASE_OPERACION_PEDIDO { get; set; }
    public string? COD_TIPO_OPERACION_PEDIDO { get; set; }
}

/// <summary>Un concepto calculado del comprobante (subtotal, IGV, total...) segun la matriz del tipo de operacion.</summary>
public class RegistroVentaConcepto
{
    public string? COD_TIPO_VALOR_CALCULO { get; set; }
    public string? DES_TIPO_VALOR_CALCULO { get; set; }
    public string? COD_TIPO_IMPUESTO { get; set; }
    public decimal? TAS_IMPUESTO { get; set; }
    public decimal? VAL_CALCULO { get; set; }
}

public class RegistroVentaDocumento
{
    public RegistroVenta Cabecera { get; set; } = new();
    public List<RegistroVentaConcepto> Conceptos { get; set; } = new();
    public List<RegistroVentaLinea> Lineas { get; set; } = new();
}

public class RegistroVentaSerie
{
    public string COD_SUCURSAL { get; set; } = "";
    public string COD_TIPO_COMPROBANTE_PAGO { get; set; } = "";
    public short NUM_SERIE_COMPROBANTE { get; set; }
    public int NUM_ULTIMO_CORRELATIVO { get; set; }
}

public class RegistroVentaEstado
{
    public string COD_ESTADO_ALIAS { get; set; } = "";
    public string? DES_ESTADO { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
}

public class RegistroVentaCombos
{
    public List<RegistroCompraTipoOperacion> TIPOS_OPERACION { get; set; } = new();
    public List<RegistroCompraTipoComprobante> TIPOS_COMPROBANTE_POR_OPERACION { get; set; } = new();
    /// <summary>Solo los de emision propia (factura, boleta...).</summary>
    public List<RegistroCompraTipoComprobante> TIPOS_COMPROBANTE { get; set; } = new();
    public List<RegistroCompraCombo> MONEDAS { get; set; } = new();
    public List<RegistroCompraCombo> FORMAS_PAGO { get; set; } = new();
    public List<RegistroCompraCombo> CONDICIONES_PAGO { get; set; } = new();
    public List<RegistroVentaSerie> SERIES { get; set; } = new();
    public List<RegistroVentaEstado> ESTADOS { get; set; } = new();
    public List<RegistroCompraCombo> INCOTERMS { get; set; } = new();
    public List<RegistroCompraCombo> PROYECTOS { get; set; } = new();
    public List<RegistroCompraTipoDescuento> TIPOS_DESCUENTO { get; set; } = new();
}

public class RegistroVentaSearchDto
{
    public string? SEARCH { get; set; }
    public string? COD_TIPO_OPERACION { get; set; }
    public decimal? COD_ENTIDAD { get; set; }
    public string? COD_ESTADO_ALIAS { get; set; }
    public DateTime? FEC_DESDE { get; set; }
    public DateTime? FEC_HASTA { get; set; }
    public int? NUM_FILAS { get; set; }
}

public class RegistroVentaGuardarDto
{
    /// <summary>0 o vacio = comprobante nuevo.</summary>
    public decimal? NUM_REGISTRO { get; set; }
    public string COD_TIPO_OPERACION { get; set; } = "";
    public decimal COD_ENTIDAD { get; set; }
    public decimal? NUM_SECUENCIA_DIRECCION { get; set; }
    public string COD_TIPO_COMPROBANTE_PAGO { get; set; } = "";
    public DateTime? FEC_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_VENCIMIENTO { get; set; }
    public string? COD_SUCURSAL { get; set; }
    public string? COD_MONEDA { get; set; }
    public decimal? FAC_TIPO_CAMBIO { get; set; }
    public string? COD_FORMA_PAGO { get; set; }
    public string? COD_CONDICION_PAGO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public string? DES_OBSERVACION { get; set; }
    public decimal? NUM_PEDIDO_COMERCIAL { get; set; }
    public DateTime? FEC_RECEPCION { get; set; }
    public string? COD_CENTRO_COSTO_SOLICITANTE { get; set; }
    public string? COD_CENTRO_COSTO_DESTINO { get; set; }
    public int? COD_MOTIVO { get; set; }
    public int? NUM_PROYECTO { get; set; }
    public string? NUM_LOTE_CONTROL { get; set; }
    public string? COD_INCOTERM { get; set; }
    public int? COD_TIPO_DESCUENTO { get; set; }
}

public class RegistroVentaLineaGuardarDto
{
    public decimal NUM_REGISTRO { get; set; }
    /// <summary>0 o vacio = linea nueva.</summary>
    public int? NUM_SECUENCIA { get; set; }
    public string COD_PRODUCTO { get; set; } = "";
    public string? DES_PRODUCTO_COMPROBANTE { get; set; }
    public decimal CAN_PRODUCTO { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public decimal PRE_UNITARIO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public decimal? NUM_PEDIDO_COMERCIAL { get; set; }
    public int? NUM_SECUENCIA_PEDIDO_COMERCIAL { get; set; }
    public string? COD_TIPO_OPERACION_PEDIDO { get; set; }
    /// <summary>Descuento como importe; si viene, manda sobre el porcentaje.</summary>
    public decimal? VAL_DESCUENTO { get; set; }
}

public class RegistroVentaEmitirDto
{
    /// <summary>Solo si la sucursal tiene varias series para el tipo de comprobante.</summary>
    public short? NUM_SERIE_COMPROBANTE { get; set; }
}

public class RegistroVentaAnularDto
{
    public string DES_JUSTIFICACION { get; set; } = "";
}

public class RegistroVentaDesdePedidoDto
{
    public string COD_TIPO_OPERACION_PEDIDO { get; set; } = "";
    public decimal NUM_PEDIDO_COMERCIAL { get; set; }
    /// <summary>Vacio = factura si el cliente tiene RUC, boleta si no.</summary>
    public string? COD_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? COD_TIPO_OPERACION { get; set; }
}

public class RegistroVentaNotaDto
{
    public string COD_TIPO_COMPROBANTE_PAGO { get; set; } = "";
    /// <summary>Catalogo SUNAT 09 (nota de credito) o 10 (nota de debito).</summary>
    public string COD_TIPO_NOTA { get; set; } = "";
    public string DES_SUSTENTO_NOTA { get; set; } = "";
}

/// <summary>Resultado de buscar un cliente o un producto para el comprobante.</summary>
public class RegistroVentaBusqueda
{
    public string Id { get; set; } = "";
    public string Texto { get; set; } = "";
    /// <summary>Del producto: su unidad de medida.</summary>
    public string? Extra { get; set; }
}


/// <summary>Un pedido de venta asociado (o disponible para asociar) al comprobante. Mismo esquema que las ordenes del Registro de Compras.</summary>
public class RegistroVentaPedido
{
    public decimal? NUM_REGISTRO { get; set; }
    public string COD_CLASE_OPERACION { get; set; } = "";
    public string COD_TIPO_OPERACION { get; set; } = "";
    public string? DES_TIPO_OPERACION { get; set; }
    public decimal NUM_PEDIDO_COMERCIAL { get; set; }
    public string? DES_PEDIDO_COMERCIAL { get; set; }
    public DateTime? FEC_PEDIDO { get; set; }
    public string? COD_MONEDA { get; set; }
    public decimal? VAL_TOTAL { get; set; }
    public string? DES_ESTADO { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
    public string? COD_ESTADO_ALIAS { get; set; }
    public bool? FLG_BIEN { get; set; }
    public int? NUM_LINEAS_VINCULADAS { get; set; }
}

public class RegistroVentaPedidoAsociarDto
{
    public string COD_CLASE_OPERACION { get; set; } = "PEDBN";
    public string COD_TIPO_OPERACION { get; set; } = "";
    public decimal NUM_PEDIDO_COMERCIAL { get; set; }
}

/// <summary>Una linea de los pedidos asociados con lo facturado y lo que falta facturar.</summary>
public class RegistroVentaPedidoLinea
{
    public string COD_CLASE_OPERACION { get; set; } = "";
    public string COD_TIPO_OPERACION { get; set; } = "";
    public decimal NUM_PEDIDO_COMERCIAL { get; set; }
    public int NUM_SECUENCIA { get; set; }
    public string? COD_PRODUCTO { get; set; }
    public string? DES_PRODUCTO { get; set; }
    public decimal? CAN_ORDEN { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    public int? COD_TIPO_DESCUENTO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public decimal? CAN_FACTURADA { get; set; }
    public decimal? CAN_PENDIENTE { get; set; }
    public bool FLG_POR_GUIA { get; set; }
    public decimal? CAN_GUIA { get; set; }
    public decimal? CAN_POR_FACTURAR { get; set; }
}


/// <summary>Un anticipo (comprobante de venta de un tipo de operacion de anticipo) aplicado, o disponible para aplicar, a una factura.</summary>
public class RegistroVentaAnticipo
{
    public decimal NUM_REGISTRO { get; set; }
    public string? COD_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? NUM_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_COMPROBANTE_PAGO { get; set; }
    public string? COD_MONEDA { get; set; }
    public decimal VAL_TOTAL { get; set; }
    public string? DES_TIPO_OPERACION { get; set; }
    public string? COD_ESTADO_ALIAS { get; set; }
    public string? DES_ESTADO { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
    public string? DES_DETALLE { get; set; }
}


/// <summary>Una factura o boleta que una nota de credito o de debito puede afectar.</summary>
public class RegistroVentaFacturaAfectable
{
    public decimal NUM_REGISTRO { get; set; }
    public string? COD_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? DES_TIPO_COMPROBANTE_PAGO { get; set; }
    public string? NUM_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_COMPROBANTE_PAGO { get; set; }
    public string? COD_MONEDA { get; set; }
    public decimal VAL_TOTAL { get; set; }
    public string? COD_ESTADO_ALIAS { get; set; }
    public string? DES_ESTADO { get; set; }
}

public class RegistroVentaFacturaAfectadaDto
{
    public decimal NUM_REGISTRO_ORIGEN { get; set; }
    /// <summary>Catalogo SUNAT 09 (credito) o 10 (debito).</summary>
    public string COD_TIPO_NOTA { get; set; } = "";
    public string DES_SUSTENTO_NOTA { get; set; } = "";
}


/// <summary>Una guia de remision (movimiento de almacen de salida) del cliente con lo que queda por facturar.</summary>
public class RegistroVentaGuia
{
    public decimal NUM_MOVIMIENTO_ALMACEN { get; set; }
    public DateTime? FEC_MOVIMENTO_ALMACEN { get; set; }
    public string? DES_TIPO_MOVIMIENTO { get; set; }
    public string? COD_TIPO_GUIA { get; set; }
    public string? NUM_GUIA { get; set; }
    public string? DES_OBSERVACION { get; set; }
    public int NUM_LINEAS { get; set; }
    public int NUM_LINEAS_PENDIENTES { get; set; }
    public int NUM_LINEAS_EN_COMPROBANTE { get; set; }
}

public class RegistroVentaGuiaLinea
{
    public decimal NUM_MOVIMIENTO_ALMACEN { get; set; }
    public int NUM_SECUENCIA_MOVIMIENTO { get; set; }
    public string? COD_PRODUCTO { get; set; }
    public string? DES_PRODUCTO { get; set; }
    public decimal? CAN_GUIA { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public decimal? CAN_FACTURADA { get; set; }
    public decimal? CAN_PENDIENTE { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
    public decimal? NUM_PEDIDO_COMERCIAL { get; set; }
    public bool FLG_EN_COMPROBANTE { get; set; }
}

public class RegistroVentaGuiaTraerLinea
{
    public decimal NUM_MOVIMIENTO_ALMACEN { get; set; }
    public int NUM_SECUENCIA_MOVIMIENTO { get; set; }
    public decimal CAN_PRODUCTO { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    public decimal? TAS_DESCUENTO { get; set; }
}

public class RegistroVentaGuiaTraerDto
{
    public List<RegistroVentaGuiaTraerLinea> Lineas { get; set; } = new();
}
