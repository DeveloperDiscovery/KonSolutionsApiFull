using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>COMERCIAL.CATALOGOS_PRECIOS_VIGENCIAS: cuándo vale un catálogo (días de la semana, horario, fechas, feriados). Sin vigencias, el catálogo vale siempre.</summary>
public class CatalogoVigencia
{
    public int NUM_VIGENCIA { get; set; }
    public int NUM_CATALOGO_PRECIOS { get; set; }
    public string? DES_VIGENCIA { get; set; }
    public bool FLG_LUNES { get; set; }
    public bool FLG_MARTES { get; set; }
    public bool FLG_MIERCOLES { get; set; }
    public bool FLG_JUEVES { get; set; }
    public bool FLG_VIERNES { get; set; }
    public bool FLG_SABADO { get; set; }
    public bool FLG_DOMINGO { get; set; }
    /// <summary>Hora inicial y final (las dos o ninguna = todo el día). Si la final es menor que la inicial cruza la medianoche.</summary>
    public TimeSpan? HOR_INICIO { get; set; }
    public TimeSpan? HOR_FINAL { get; set; }
    public DateTime? FEC_INICIO { get; set; }
    public DateTime? FEC_FINAL { get; set; }
    /// <summary>T = cualquier día · S = solo feriados · N = no en feriados.</summary>
    public string COD_MODO_FERIADO { get; set; } = "T";
}

public class CatalogoVigenciaDto
{
    public int? NUM_VIGENCIA { get; set; }
    [Required] public int NUM_CATALOGO_PRECIOS { get; set; }
    public string? DES_VIGENCIA { get; set; }
    public bool FLG_LUNES { get; set; }
    public bool FLG_MARTES { get; set; }
    public bool FLG_MIERCOLES { get; set; }
    public bool FLG_JUEVES { get; set; }
    public bool FLG_VIERNES { get; set; }
    public bool FLG_SABADO { get; set; }
    public bool FLG_DOMINGO { get; set; }
    public TimeSpan? HOR_INICIO { get; set; }
    public TimeSpan? HOR_FINAL { get; set; }
    public DateTime? FEC_INICIO { get; set; }
    public DateTime? FEC_FINAL { get; set; }
    public string? COD_MODO_FERIADO { get; set; }
}

/// <summary>Unidad de negocio → canal de venta → subcanal, para elegirlos en el catálogo.</summary>
public class CatalogoCanalOpcion
{
    public int NUM_UNIDAD_NEGOCIO { get; set; }
    public string? DES_UNIDAD_NEGOCIO { get; set; }
    public int NUM_CANAL_VENTA { get; set; }
    public string? DES_CANAL_VENTA { get; set; }
    public int? NUM_SUB_CANAL_VENTA { get; set; }
    public string? DES_SUB_CANAL_VENTA { get; set; }
}
