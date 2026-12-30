using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Seguridad;

/// <summary>Entidad ROLES_USUARIO_EMPRESAS - tipos equivalentes a la BD.
/// Asignación de Empresas por Rol (un usuario hereda las empresas de su rol,
/// igual que ya hereda sus permisos de Opciones por rol).</summary>
public class RolesUsuarioEmpresas
{
    public string COD_ROL_USUARIO { get; set; } = string.Empty;
    public string COD_EMPRESA { get; set; } = string.Empty;
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
    public DateTime? FEC_REGISTRO { get; set; }
    public string COD_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string COD_ESTACION_ACTUALIZACION { get; set; } = string.Empty;
    public DateTime? FEC_ACTUALIZACION { get; set; }
    public string DES_ROL_USUARIO { get; set; } = string.Empty;
    public string DES_NOMBRE_EMPRESA { get; set; } = string.Empty;
}

public class RolesUsuarioEmpresasInsertDto
{
    [Required] public string COD_ROL_USUARIO { get; set; } = string.Empty;
    [Required] public string COD_EMPRESA { get; set; } = string.Empty;
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class RolesUsuarioEmpresasSearchDto
{
    [Required] public string COD_ROL_USUARIO { get; set; } = string.Empty;
    public string? Search { get; set; }
}
