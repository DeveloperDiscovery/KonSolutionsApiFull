using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Estandar;

/// <summary>Entidad ESTANDAR.EMPRESAS — tipos equivalentes a la BD. A propósito no incluye
/// "Nombre de la aplicación": ese campo sigue viviendo solo en ConfiguracionGeneral
/// (DES_NOMBRE_APLICACION), que es un único registro de ajustes de la app, no una empresa.</summary>
public class Empresas
{
    public string COD_EMPRESA { get; set; } = string.Empty;
    public string DES_NOMBRE_EMPRESA { get; set; } = string.Empty;
    public decimal? COD_ENTIDAD { get; set; }
    public string? NUM_DOCUMENTO_IDENTIDAD { get; set; }
    public string? DES_DOMICILIO_FISCAL { get; set; }
    public string? DES_REFERENCIA_FISCAL { get; set; }
    public string? COD_PAIS { get; set; }
    public string? COD_UBIGEO { get; set; }
    public string? COD_TIPO_EMPRESA { get; set; }
    public string? COD_TIPO_AUTORIZACION_COMERCIAL { get; set; }
    public byte[]? IMG_LOGO_EMPRESA { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
    public DateTime? FEC_REGISTRO { get; set; }
    public string COD_USUARIO_ACTUALIZACION { get; set; } = string.Empty;
    public string COD_ESTACION_ACTUALIZACION { get; set; } = string.Empty;
    public DateTime? FEC_ACTUALIZACION { get; set; }

    // Descripciones traídas por los JOIN de las SP (solo lectura).
    public string? DES_NOMBRE_COMPLETO { get; set; }
    public string? DES_PAIS { get; set; }
    public string? DES_UBIGEO { get; set; }
    public string? DES_TIPO_EMPRESA { get; set; }
    public string? DES_ESTADO { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
}

public class EmpresasInsertDto
{
    /// <summary>No se digita: PROC_ESTANDAR_EMPRESAS_INSERT asigna el siguiente correlativo
    /// de 3 dígitos y descarta lo que llegue acá.</summary>
    public string? COD_EMPRESA { get; set; }
    [Required] public string DES_NOMBRE_EMPRESA { get; set; } = string.Empty;
    public decimal? COD_ENTIDAD { get; set; }
    public string? NUM_DOCUMENTO_IDENTIDAD { get; set; }
    public string? DES_DOMICILIO_FISCAL { get; set; }
    public string? DES_REFERENCIA_FISCAL { get; set; }
    public string? COD_PAIS { get; set; }
    public string? COD_UBIGEO { get; set; }
    public string? COD_TIPO_EMPRESA { get; set; }
    public string? COD_TIPO_AUTORIZACION_COMERCIAL { get; set; }
    public byte[]? IMG_LOGO_EMPRESA { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class EmpresasUpdateDto
{
    [Required] public string COD_EMPRESA { get; set; } = string.Empty;
    [Required] public string DES_NOMBRE_EMPRESA { get; set; } = string.Empty;
    public decimal? COD_ENTIDAD { get; set; }
    public string? NUM_DOCUMENTO_IDENTIDAD { get; set; }
    public string? DES_DOMICILIO_FISCAL { get; set; }
    public string? DES_REFERENCIA_FISCAL { get; set; }
    public string? COD_PAIS { get; set; }
    public string? COD_UBIGEO { get; set; }
    public string? COD_TIPO_EMPRESA { get; set; }
    public string? COD_TIPO_AUTORIZACION_COMERCIAL { get; set; }
    /// <summary>Solo se manda cuando el usuario cambia el logo. Nulo conserva el actual
    /// (ver PROC_ESTANDAR_EMPRESAS_UPDATE: ISNULL(@IMG_LOGO_EMPRESA, [IMG_LOGO_EMPRESA])).</summary>
    public byte[]? IMG_LOGO_EMPRESA { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string COD_USUARIO_REGISTRO { get; set; } = string.Empty;
    public string COD_ESTACION_REGISTRO { get; set; } = string.Empty;
}

public class EmpresasSearchDto
{
    public string? Search { get; set; }
}
