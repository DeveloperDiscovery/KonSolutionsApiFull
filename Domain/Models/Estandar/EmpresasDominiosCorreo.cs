using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Estandar;

/// <summary>Entidad ESTANDAR.EMPRESAS_DOMINIOS_CORREO — dominios de correo válidos de UNA
/// empresa (sub-grilla "Dominios de correo de la empresa" del diálogo de Empresas). No es lo
/// mismo que ENTORNO.DOMINIOS_EMPRESA: esa es la lista única/global que usa Usuarios para
/// sugerir el correo institucional; esta es propia de cada empresa.</summary>
public class EmpresasDominiosCorreo
{
    public int COD_EMPRESA_DOMINIO { get; set; }
    public string COD_EMPRESA { get; set; } = string.Empty;
    public string DES_DOMINIO_EMPRESA { get; set; } = string.Empty;
}

public class EmpresasDominiosCorreoInsertDto
{
    [Required] public string COD_EMPRESA { get; set; } = string.Empty;
    [Required] public string DES_DOMINIO_EMPRESA { get; set; } = string.Empty;
}
