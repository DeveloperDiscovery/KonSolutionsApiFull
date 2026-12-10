using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Entidad CATALOGOS_PRECIOS - tipos equivalentes a la BD.</summary>
public class CatalogosPrecios
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    public string DES_CATALOGO_PRECIOS { get; set; } = string.Empty;
    public int? NUM_PERIODO_VENTAS { get; set; }
    public string COD_TIPO_CATALOGO_PRECIO { get; set; } = string.Empty;
    public string COD_MONEDA { get; set; } = string.Empty;
    public int? NUM_UNIDAD_COMERCIAL { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    public int? NUM_SUB_CANAL_VENTA { get; set; }
    /// <summary>Entidad de la empresa (por defecto la de la configuracion general) a la que pertenecen la temporada y la coleccion.</summary>
    public decimal? COD_ENTIDAD_EMPRESA { get; set; }
    public int? NUM_TEMPORADA { get; set; }
    public int? NUM_COLECCION { get; set; }
    /// <summary>Sucursal y zona del catalogo (opcionales; sin ellas vale para todas). La zona hereda: vale tambien para sus zonas hijas.</summary>
    public string? COD_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    /// <summary>Promocion (descuento sobre la carta), si se puede acumular con otras (combinable) y su prioridad (1 = la de mayor prioridad).</summary>
    public bool FLG_PROMOCION { get; set; }
    public bool FLG_COMBINABLE { get; set; }
    public int? NUM_PRIORIDAD { get; set; }
    public string? DES_SUCURSAL { get; set; }
    public string? DES_ZONIFICACION { get; set; }
    /// <summary>Cuantas vigencias (dias / horas / fechas) tiene; 0 = vale siempre.</summary>
    public int NUM_VIGENCIAS { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
    public DateTime? FEC_REGISTRO { get; set; }
    public string COD_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string COD_ESTACION_ACTUALIZACION { get; set; } = string.Empty;
    public DateTime? FEC_ACTUALIZACION { get; set; }
    public string DES_BACKCOLOR { get; set; } = string.Empty;
    public string DES_ESTADO { get; set; } = string.Empty;
    public string DES_FORECOLOR { get; set; } = string.Empty;
    public string DES_MONEDA { get; set; } = string.Empty;
    public string DES_TIPO_CATALOGO_PRECIO { get; set; } = string.Empty;
    public string DES_PERIODO { get; set; } = string.Empty;
    public string? DES_ENTIDAD_EMPRESA { get; set; }
    public string? DES_TEMPORADA { get; set; }
    public string? DES_COLECCION { get; set; }
    public int? NUM_UNIDAD_NEGOCIO { get; set; }
    public int? NUM_PERIODO { get; set; }
}

public class CatalogosPreciosInsertDto
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    [Required] public string DES_CATALOGO_PRECIOS { get; set; } = string.Empty;
    public int? NUM_PERIODO_VENTAS { get; set; }
    [Required] public string COD_TIPO_CATALOGO_PRECIO { get; set; } = string.Empty;
    [Required] public string COD_MONEDA { get; set; } = string.Empty;
    public int? NUM_UNIDAD_COMERCIAL { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    public int? NUM_SUB_CANAL_VENTA { get; set; }
    /// <summary>Entidad de la empresa (por defecto la de la configuracion general) a la que pertenecen la temporada y la coleccion.</summary>
    public decimal? COD_ENTIDAD_EMPRESA { get; set; }
    public int? NUM_TEMPORADA { get; set; }
    public int? NUM_COLECCION { get; set; }
    /// <summary>Sucursal y zona del catalogo (opcionales; sin ellas vale para todas). La zona hereda: vale tambien para sus zonas hijas.</summary>
    public string? COD_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    /// <summary>Promocion (descuento sobre la carta), si se puede acumular con otras (combinable) y su prioridad (1 = la de mayor prioridad).</summary>
    public bool FLG_PROMOCION { get; set; }
    public bool FLG_COMBINABLE { get; set; }
    public int? NUM_PRIORIDAD { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class CatalogosPreciosUpdateDto
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    [Required] public string DES_CATALOGO_PRECIOS { get; set; } = string.Empty;
    public int? NUM_PERIODO_VENTAS { get; set; }
    [Required] public string COD_TIPO_CATALOGO_PRECIO { get; set; } = string.Empty;
    [Required] public string COD_MONEDA { get; set; } = string.Empty;
    public int? NUM_UNIDAD_COMERCIAL { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    public int? NUM_SUB_CANAL_VENTA { get; set; }
    /// <summary>Entidad de la empresa (por defecto la de la configuracion general) a la que pertenecen la temporada y la coleccion.</summary>
    public decimal? COD_ENTIDAD_EMPRESA { get; set; }
    public int? NUM_TEMPORADA { get; set; }
    public int? NUM_COLECCION { get; set; }
    /// <summary>Sucursal y zona del catalogo (opcionales; sin ellas vale para todas). La zona hereda: vale tambien para sus zonas hijas.</summary>
    public string? COD_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    /// <summary>Promocion (descuento sobre la carta), si se puede acumular con otras (combinable) y su prioridad (1 = la de mayor prioridad).</summary>
    public bool FLG_PROMOCION { get; set; }
    public bool FLG_COMBINABLE { get; set; }
    public int? NUM_PRIORIDAD { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

/// <summary>Copiar un catalogo de precios: descripcion del nuevo y, opcional, % de ajuste a todos los precios (10 sube 10 %, -5 baja 5 %).</summary>
public class CatalogoCopiarDto
{
    [Required] public string DES_CATALOGO_PRECIOS { get; set; } = string.Empty;
    public decimal? PORCENTAJE_AJUSTE { get; set; }
}

public class CatalogosPreciosSearchDto
{
    public string? Search { get; set; }
}
/// <summary>Grupo / familia / subfamilia (con descripciones) para los combos en cascada de la seleccion multiple.</summary>
public class CatalogoClasificacion
{
    public string COD_GRUPO_PRODUCTO { get; set; } = string.Empty;
    public string? DES_GRUPO_PRODUCTO { get; set; }
    public string? COD_FAMILIA_PRODUCTO { get; set; }
    public string? DES_FAMILIA_PRODUCTO { get; set; }
    public string? COD_SUB_FAMILIA_PRODUCTO { get; set; }
    public string? DES_SUB_FAMILIA_PRODUCTO { get; set; }
}

/// <summary>Producto que todavia no esta en el catalogo; FLG_COMBO = su familia esta en las reglas de combo.</summary>
public class CatalogoProductoFiltro
{
    public string COD_PRODUCTO { get; set; } = string.Empty;
    public string? DES_PRODUCTO { get; set; }
    public string? COD_GRUPO_PRODUCTO { get; set; }
    public string? DES_GRUPO_PRODUCTO { get; set; }
    public string? COD_FAMILIA_PRODUCTO { get; set; }
    public string? DES_FAMILIA_PRODUCTO { get; set; }
    public string? COD_SUB_FAMILIA_PRODUCTO { get; set; }
    public string? DES_SUB_FAMILIA_PRODUCTO { get; set; }
    public string? COD_TIPO_PRODUCTO { get; set; }
    public bool FLG_COMBO { get; set; }
}

/// <summary>Componente de la composicion de un producto combo.</summary>
public class CatalogoComboComponente
{
    public string COD_PRODUCTO_COMPONENTE { get; set; } = string.Empty;
    public string? DES_PRODUCTO { get; set; }
    public decimal? CAN_CONSUMO { get; set; }
}
