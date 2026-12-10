namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Una linea del comprobante tal como la necesita el XML de SUNAT. PRE_UNITARIO y VAL_VENTA van SIN IGV; el descuento de la linea ya esta restado en VAL_VENTA.</summary>
public class LineaComprobanteUbl
{
    public int NUM_SECUENCIA { get; set; }
    public string? COD_PRODUCTO { get; set; }
    public string? DES_PRODUCTO { get; set; }
    public string COD_UNIDAD_MEDIDA_SUNAT { get; set; } = "NIU";
    public decimal CAN_PRODUCTO { get; set; }
    public decimal PRE_UNITARIO { get; set; }
    public decimal VAL_DESCUENTO { get; set; }
    public decimal VAL_VENTA { get; set; }
    /// <summary>Tasa de IGV de la linea (18, 10...). 0 si no hay.</summary>
    public decimal TAS_IGV { get; set; }
    /// <summary>Catalogo SUNAT 07: 10 gravado, 20 exonerado, 30 inafecto, 40 exportacion...</summary>
    public string COD_TIPO_AFECTACION_IGV { get; set; } = "10";
}

/// <summary>Los datos del comprobante para generar el XML (resultado de PROC_FINANZAS_REGISTRO_VENTAS_XML_DATOS).</summary>
/// <summary>Un concepto de FINANZAS.COMPROBANTES_PAGO_CALCULO con su descripcion (se imprime completo en el PDF).</summary>
public class CalculoComprobante
{
    public string COD_TIPO_VALOR_CALCULO { get; set; } = "";
    public string DES_TIPO_VALOR_CALCULO { get; set; } = "";
    public decimal? TAS_IMPUESTO { get; set; }
    public decimal VAL_CALCULO { get; set; }
}

public class DatosComprobanteUbl
{
    public decimal NUM_REGISTRO { get; set; }
    public string NUM_COMPROBANTE_PAGO { get; set; } = "";
    public DateTime FEC_COMPROBANTE_PAGO { get; set; }
    public DateTime? FEC_VENCIMIENTO { get; set; }
    /// <summary>Hora de emision (HH:mm:ss); si no se indica se usa la actual.</summary>
    public TimeSpan? HOR_EMISION { get; set; }
    public string COD_MONEDA { get; set; } = "PEN";
    public decimal VAL_TOTAL { get; set; }
    public string? DES_OBSERVACION { get; set; }
    public string COD_TIPO_OPERACION_SUNAT { get; set; } = "0101";
    /// <summary>01 factura, 03 boleta, 07 nota de credito, 08 nota de debito.</summary>
    public int COD_COMPROBANTE_PAGO_SUNAT { get; set; }
    public string COD_ESTADO_ALIAS { get; set; } = "";
    public string EMISOR_RUC { get; set; } = "";
    public string EMISOR_RAZON_SOCIAL { get; set; } = "";
    public string? EMISOR_NOMBRE_COMERCIAL { get; set; }
    public string? EMISOR_DOMICILIO { get; set; }
    public string? EMISOR_UBIGEO { get; set; }
    public string EMISOR_COD_ESTABLECIMIENTO { get; set; } = "0000";
    /// <summary>Catalogo SUNAT 06 (6 RUC, 1 DNI, 4 carnet de extranjeria, 7 pasaporte, 0 sin documento).</summary>
    public string? CLIENTE_DOC_TIPO { get; set; }
    public string? CLIENTE_DOC_NUMERO { get; set; }
    public string? CLIENTE_NOMBRE { get; set; }
    /// <summary>Solo notas: tipo de nota (catalogo 09 / 10), sustento y comprobante que corrigen.</summary>
    public string? COD_TIPO_NOTA { get; set; }
    public string? DES_SUSTENTO_NOTA { get; set; }
    public string? ORIGEN_NUM_COMPROBANTE { get; set; }
    public int? ORIGEN_COD_SUNAT { get; set; }
    public List<LineaComprobanteUbl> Lineas { get; set; } = new();
    /// <summary>Todos los conceptos del comprobante (solo para la representacion impresa).</summary>
    public List<CalculoComprobante> Calculos { get; set; } = new();
    /// <summary>Logo de la empresa (solo para la representacion impresa).</summary>
    public byte[]? EMISOR_LOGO { get; set; }
    /// <summary>Boleta POR CONSUMO: en la representacion impresa el detalle se reemplaza por una sola linea.</summary>
    public bool FLG_POR_CONSUMO { get; set; }
    /// <summary>Formas de pago con que se cobro (solo para la representacion impresa).</summary>
    public List<PagoComprobante> Pagos { get; set; } = new();
}

public class PagoComprobante
{
    public string DES_FORMA_PAGO { get; set; } = "";
    public decimal VAL_IMPORTE { get; set; }
}

public class ResultadoXmlComprobante
{
    public string NOMBRE_ARCHIVO { get; set; } = "";
    /// <summary>DigestValue de la firma (base64): es el hash que va en el codigo QR.</summary>
    public string COD_HASH { get; set; } = "";
    public string XML { get; set; } = "";
    public decimal VAL_TOTAL { get; set; }
}
