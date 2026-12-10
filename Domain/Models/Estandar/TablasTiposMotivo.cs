using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Estandar;

public class TablasTiposMotivo
{
    public string  DES_TABLA       { get; set; } = string.Empty;
    public int?    COD_TIPO_MOTIVO { get; set; }

    // Viene por JOIN a ESTANDAR.TIPOS_MOTIVOS (Showall/Showcombox/Search) — no lo trae Showbyid.
    public string? DES_TIPO_MOTIVO { get; set; }
}

public class TablasTiposMotivoInsertDto
{
    [Required] public string DES_TABLA { get; set; } = string.Empty;
    public int COD_TIPO_MOTIVO { get; set; }
}

public class TablasTiposMotivoSearchDto
{
    public string? Search { get; set; }
}

