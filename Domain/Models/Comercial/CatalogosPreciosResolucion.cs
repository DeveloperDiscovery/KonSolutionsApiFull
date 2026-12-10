namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Un paso del calculo del precio: el catalogo base (COD_TIPO = B) o una promocion aplicada (P).</summary>
public class PrecioResueltoPaso
{
    public int NUM_ORDEN { get; set; }
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    public string? DES_CATALOGO_PRECIOS { get; set; }
    public string COD_TIPO { get; set; } = string.Empty;
    public decimal? PRE_ANTES { get; set; }
    public decimal? PRE_DESPUES { get; set; }
    public decimal? VAL_DESCUENTO { get; set; }
    public bool FLG_RECORTADO { get; set; }
}

/// <summary>Resultado de dbo.PROC_COMERCIAL_PRECIO_RESOLVER: precio base, promociones aplicadas y precio final. Sin precio: todo vacio.</summary>
public class PrecioResuelto
{
    public int? NUM_CATALOGO_BASE { get; set; }
    public decimal? PRE_BASE { get; set; }
    public decimal? PRE_FINAL { get; set; }
    public decimal? VAL_DESCUENTO_TOTAL { get; set; }
    public decimal? TAS_DESCUENTO_TOTAL { get; set; }
    /// <summary>Catalogos de las promociones aplicadas, separados por coma.</summary>
    public string? DES_PROMOCIONES { get; set; }
    /// <summary>true si el descuento maximo configurado recorto alguna promocion.</summary>
    public bool FLG_TOPE { get; set; }
    public List<PrecioResueltoPaso> PASOS { get; set; } = new();
}

public class PrecioResolverDto
{
    public string COD_PRODUCTO { get; set; } = string.Empty;
    public DateTime? FECHA_HORA { get; set; }
    public int? NUM_UNIDAD_COMERCIAL { get; set; }
    public int? NUM_UNIDAD_NEGOCIO { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    public string? COD_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    public string? COD_MONEDA { get; set; }
}
