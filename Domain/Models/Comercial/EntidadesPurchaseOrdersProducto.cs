namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>Grupo / familia / sub familia de producto de una Purchase Order (script 379). Clave (COD_ENTIDAD, NUM_PURCHASE_ORDER); los tres códigos pueden ser nulos.</summary>
public class EntidadesPurchaseOrdersProducto
{
    public decimal? COD_ENTIDAD { get; set; }
    public string NUM_PURCHASE_ORDER { get; set; } = "";
    public string? COD_GRUPO_PRODUCTO { get; set; }
    public string? DES_GRUPO_PRODUCTO { get; set; }
    public string? COD_FAMILIA_PRODUCTO { get; set; }
    public string? DES_FAMILIA_PRODUCTO { get; set; }
    public string? COD_SUB_FAMILIA_PRODUCTO { get; set; }
    public string? DES_SUB_FAMILIA_PRODUCTO { get; set; }
}
