using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Entidad CATALOGOS_PRECIOS_DETALLE_COMBO - tipos equivalentes a la BD.</summary>
public class CatalogosPreciosDetalleCombo
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    public string COD_PRODUCTO { get; set; } = string.Empty;
    public string COD_PRODUCTO_COMBO { get; set; } = string.Empty;
    public string COD_SKU_INTERMEDIARIO { get; set; } = string.Empty;
    public string DES_SKU_INTERMEDIARIO { get; set; } = string.Empty;
    public decimal? PRE_UNITARIO { get; set; }
    /// <summary>Cantidad del componente en el combo (NULL = 1).</summary>
    public decimal? CAN_PRODUCTO_COMBO { get; set; }
    /// <summary>El componente se puede cambiar por otro producto de su misma sub familia (POS).</summary>
    public bool FLG_CAMBIO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
    public DateTime? FEC_REGISTRO { get; set; }
    public string COD_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string COD_ESTACION_ACTUALIZACION { get; set; } = string.Empty;
    public DateTime? FEC_ACTUALIZACION { get; set; }
    public string DES_DETALLADA { get; set; } = string.Empty;
    public string DES_PRODUCTO { get; set; } = string.Empty;
}

public class CatalogosPreciosDetalleComboInsertDto
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    [Required] public string COD_PRODUCTO { get; set; } = string.Empty;
    [Required] public string COD_PRODUCTO_COMBO { get; set; } = string.Empty;
    public string? COD_SKU_INTERMEDIARIO { get; set; }
    public string? DES_SKU_INTERMEDIARIO { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    /// <summary>Cantidad del componente en el combo (NULL = 1).</summary>
    public decimal? CAN_PRODUCTO_COMBO { get; set; }
    /// <summary>Cambiable por otro producto de la misma sub familia. NULL = no cambia lo que ya tiene (modificacion) / FALSE (alta).</summary>
    public bool? FLG_CAMBIO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class CatalogosPreciosDetalleComboUpdateDto
{
    public int? NUM_CATALOGO_PRECIOS { get; set; }
    [Required] public string COD_PRODUCTO { get; set; } = string.Empty;
    [Required] public string COD_PRODUCTO_COMBO { get; set; } = string.Empty;
    public string? COD_SKU_INTERMEDIARIO { get; set; }
    public string? DES_SKU_INTERMEDIARIO { get; set; }
    public decimal? PRE_UNITARIO { get; set; }
    /// <summary>Cantidad del componente en el combo (NULL = 1).</summary>
    public decimal? CAN_PRODUCTO_COMBO { get; set; }
    /// <summary>Cambiable por otro producto de la misma sub familia. NULL = no cambia lo que ya tiene (modificacion) / FALSE (alta).</summary>
    public bool? FLG_CAMBIO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class CatalogosPreciosDetalleComboSearchDto
{
    public string? Search { get; set; }
}