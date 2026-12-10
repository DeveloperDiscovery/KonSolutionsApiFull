namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>COMERCIAL.ENTIDADES_PURCHARSE_ORDERS_ESPECIFICACIONES_TECNICAS (script 382): un ítem técnico (marca, modelo, color, talla...) asignado a UNA purchase order, tomado de los exclusivos del cliente. No confundir con el detalle por despacho (embalaje).</summary>
public class PoEspecificacion
{
    public decimal? COD_ENTIDAD { get; set; }
    public string NUM_PURCHASE_ORDER { get; set; } = "";
    public string COD_ESPECIFICACION_TECNICA { get; set; } = "";
    public string? DES_ESPECIFICACION_TECNICA { get; set; }
    public int? COD_ITEM_TECNICO { get; set; }
    public string? DES_ITEM_TECNICO { get; set; }
    public string? DES_COLOR { get; set; }
    public int? NUM_ORDEN_PRESENTACION { get; set; }
}
public class PoEspecItem { public string E { get; set; } = ""; public int I { get; set; } }
/// <summary>Deja la PO con EXACTAMENTE estos ítems.</summary>
public class PoEspecificacionesSetDto { public decimal? COD_ENTIDAD { get; set; } public string NUM_PURCHASE_ORDER { get; set; } = ""; public List<PoEspecItem> ITEMS { get; set; } = new(); }
