namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Respuesta de SUNAT (o del OSE) a un envio o a la consulta de un ticket.</summary>
public class SunatRespuesta
{
    /// <summary>ACE aceptado, REC rechazado, ERR error tecnico (se puede reintentar), ENV ticket recibido (resumenes), PRO en proceso.</summary>
    public string Resultado { get; set; } = "ERR";
    public string? Codigo { get; set; }
    public string? Descripcion { get; set; }
    public byte[]? CdrZip { get; set; }
    public string? Ticket { get; set; }
}

public class LineaResumenUbl
{
    public int NUM_LINEA { get; set; }
    public decimal NUM_REGISTRO { get; set; }
    /// <summary>03 boleta, 07 nota de credito, 08 nota de debito (resumen); 01, 07, 08 (baja).</summary>
    public int COD_COMPROBANTE_PAGO_SUNAT { get; set; }
    public string NUM_COMPROBANTE_PAGO { get; set; } = "";
    public string? CLIENTE_DOC_TIPO { get; set; }
    public string? CLIENTE_DOC_NUMERO { get; set; }
    /// <summary>1 adicionar, 3 anular.</summary>
    public string COD_CONDICION { get; set; } = "1";
    public string? DES_MOTIVO { get; set; }
    public string? ORIGEN_NUM_COMPROBANTE { get; set; }
    public int? ORIGEN_COD_SUNAT { get; set; }
    public string COD_MONEDA { get; set; } = "PEN";
    public decimal Gravado { get; set; }
    public decimal Exonerado { get; set; }
    public decimal Inafecto { get; set; }
    public decimal Igv { get; set; }
    public decimal Total { get; set; }
}

public class DatosResumenUbl
{
    public int NUM_RESUMEN { get; set; }
    /// <summary>RC resumen diario de boletas, RA comunicacion de baja.</summary>
    public string COD_TIPO { get; set; } = "RC";
    public DateTime FEC_REFERENCIA { get; set; }
    public DateTime FEC_GENERACION { get; set; }
    public string DES_IDENTIFICADOR { get; set; } = "";
    public string EMISOR_RUC { get; set; } = "";
    public string EMISOR_RAZON_SOCIAL { get; set; } = "";
    public List<LineaResumenUbl> Lineas { get; set; } = new();
}

public class ResumenSunat
{
    public int NUM_RESUMEN { get; set; }
    public string COD_TIPO { get; set; } = "";
    public DateTime FEC_REFERENCIA { get; set; }
    public DateTime FEC_GENERACION { get; set; }
    public string DES_IDENTIFICADOR { get; set; } = "";
    public string COD_ESTADO { get; set; } = "";
    public string? NUM_TICKET { get; set; }
    public string? COD_RESPUESTA { get; set; }
    public string? DES_RESPUESTA { get; set; }
    public DateTime? FEC_REGISTRO { get; set; }
    public int NUM_COMPROBANTES { get; set; }
    public bool FLG_XML { get; set; }
    public bool FLG_CDR { get; set; }
}

public class ResumenCrearDto
{
    /// <summary>RC o RA.</summary>
    public string COD_TIPO { get; set; } = "RC";
    public DateTime FEC_REFERENCIA { get; set; }
}

public class SunatEnvioHistorial
{
    public int NUM_ENVIO { get; set; }
    public string COD_RESULTADO { get; set; } = "";
    public string? COD_RESPUESTA { get; set; }
    public string? DES_RESPUESTA { get; set; }
    public DateTime FEC_ENVIO { get; set; }
    public string? COD_USUARIO_REGISTRO { get; set; }
    public bool FLG_CDR { get; set; }
}
