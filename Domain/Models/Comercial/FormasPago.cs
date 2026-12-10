using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Entidad FORMAS_PAGO - tipos equivalentes a la BD.</summary>
public class FormasPago
{
    public int? COD_FORMA_PAGO { get; set; }
    public string DES_FORMA_PAGO { get; set; } = string.Empty;
    public bool? FLG_EFECTIVO { get; set; }
    public bool? FLG_TARJETA { get; set; }
    public bool? FLG_PAYPAL { get; set; }
    public bool? FLG_BILLETERA_ELECTRONICA { get; set; }
    public bool? FLG_LETRA_CAMBIO { get; set; }
    public bool? FLG_DEPOSITO { get; set; }
    public bool? FLG_TRANSFERENCIA { get; set; }
    public bool? FLG_NOTA_CREDITO { get; set; }
    public bool? FLG_DETRACCION { get; set; }
    public bool? FLG_CHEQUE { get; set; }
    public bool? FLG_POS { get; set; }
    public bool? FLG_RENDICION { get; set; }
    public string COD_FORMA_PAGO_SUNAT { get; set; } = string.Empty;
    public byte[]? IMG_ICONO { get; set; }
    /// <summary>Cadena del QR del comercio (EMV) con la que el POS arma el QR dinamico de las billeteras; {MONTO} se reemplaza por el importe.</summary>
    public string? DES_QR_PLANTILLA { get; set; }
}

public class FormasPagoInsertDto
{
    public int? COD_FORMA_PAGO { get; set; }
    [Required] public string DES_FORMA_PAGO { get; set; } = string.Empty;
    public bool? FLG_EFECTIVO { get; set; }
    public bool? FLG_TARJETA { get; set; }
    public bool? FLG_PAYPAL { get; set; }
    public bool? FLG_BILLETERA_ELECTRONICA { get; set; }
    public bool? FLG_LETRA_CAMBIO { get; set; }
    public bool? FLG_DEPOSITO { get; set; }
    public bool? FLG_TRANSFERENCIA { get; set; }
    public bool? FLG_NOTA_CREDITO { get; set; }
    public bool? FLG_DETRACCION { get; set; }
    public bool? FLG_CHEQUE { get; set; }
    public bool? FLG_POS { get; set; }
    public bool? FLG_RENDICION { get; set; }
    [Required] public string COD_FORMA_PAGO_SUNAT { get; set; } = string.Empty;
    public byte[]? IMG_ICONO { get; set; }
    /// <summary>Cadena del QR del comercio (EMV) con la que el POS arma el QR dinamico de las billeteras; {MONTO} se reemplaza por el importe.</summary>
    public string? DES_QR_PLANTILLA { get; set; }
}

public class FormasPagoUpdateDto
{
    public int? COD_FORMA_PAGO { get; set; }
    [Required] public string DES_FORMA_PAGO { get; set; } = string.Empty;
    public bool? FLG_EFECTIVO { get; set; }
    public bool? FLG_TARJETA { get; set; }
    public bool? FLG_PAYPAL { get; set; }
    public bool? FLG_BILLETERA_ELECTRONICA { get; set; }
    public bool? FLG_LETRA_CAMBIO { get; set; }
    public bool? FLG_DEPOSITO { get; set; }
    public bool? FLG_TRANSFERENCIA { get; set; }
    public bool? FLG_NOTA_CREDITO { get; set; }
    public bool? FLG_DETRACCION { get; set; }
    public bool? FLG_CHEQUE { get; set; }
    public bool? FLG_POS { get; set; }
    public bool? FLG_RENDICION { get; set; }
    [Required] public string COD_FORMA_PAGO_SUNAT { get; set; } = string.Empty;
    public byte[]? IMG_ICONO { get; set; }
    /// <summary>Cadena del QR del comercio (EMV) con la que el POS arma el QR dinamico de las billeteras; {MONTO} se reemplaza por el importe.</summary>
    public string? DES_QR_PLANTILLA { get; set; }
}

public class FormasPagoSearchDto
{
    public string? Search { get; set; }
}