namespace KonSolutionsApi.Domain.Models.Estandar;

/// <summary>Preferencia de una grilla para un usuario: la clave de la grilla y su layout en JSON (anchos, alto, orden, filtros).</summary>
public class GrillaLayout
{
    public string COD_GRILLA { get; set; } = "";
    public string DES_LAYOUT { get; set; } = "";
}
