using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>COMERCIAL.TIPOS_UNIDAD_COMERCIAL: clase de unidad comercial (mesa, stand, locker...) con su ícono para el plano.</summary>
public class ComercialTiposUnidadComercial
{
    public string COD_TIPO_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    public string? DES_TIPO_UNIDAD_COMERCIAL { get; set; }
    public bool FLG_MESA { get; set; }
    public bool FLG_STAND { get; set; }
    public bool FLG_LOCKER { get; set; }
    public bool FLG_HABITACION { get; set; }
    /// <summary>Bodega (storage).</summary>
    public bool FLG_STORAGE { get; set; }
    /// <summary>Reparto a domicilio (delivery).</summary>
    public bool FLG_DELIVERY { get; set; }
    /// <summary>Para llevar (to take home).</summary>
    public bool FLG_TO_TAKE_HOME { get; set; }
    public byte[]? IMG_PICTURE { get; set; }
    /// <summary>Unidad de medida de la capacidad de las unidades de este tipo (personas, casilleros...).</summary>
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public string? DES_UNIDAD_MEDIDA { get; set; }
    /// <summary>Tipo de estado (ESTANDAR.TIPOS_ESTADOS) de los MODULOS de este tipo.</summary>
    public int? COD_TIPO_ESTADO { get; set; }
    public string? DES_TIPO_ESTADO { get; set; }
    /// <summary>Canal de venta de las unidades de este tipo (unidad de negocio + canal; opcional).</summary>
    public int? NUM_UNIDAD_NEGOCIO { get; set; }
    public string? DES_UNIDAD_NEGOCIO { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    public string? DES_CANAL_VENTA { get; set; }
    /// <summary>Clase y tipo de operación que usan los pedidos de las unidades de este tipo (se eligen solos al elegir la unidad).</summary>
    public string? COD_CLASE_OPERACION { get; set; }
    public string? COD_TIPO_OPERACION { get; set; }
    public string? DES_TIPO_OPERACION { get; set; }
    /// <summary>Colores con que el POS pinta las unidades de este tipo (si su zona no tiene color).</summary>
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
    /// <summary>Unidad de pedidos por aplicación de delivery (Rappi, PedidosYa...).</summary>
    public bool FLG_DELIVERY_APP { get; set; }
}

/// <summary>Canal de venta con su unidad de negocio (para elegirlo en el tipo de unidad).</summary>
public class ComercialCanalOpcion
{
    public int NUM_UNIDAD_NEGOCIO { get; set; }
    public string? DES_UNIDAD_NEGOCIO { get; set; }
    public int NUM_CANAL_VENTA { get; set; }
    public string? DES_CANAL_VENTA { get; set; }
}

/// <summary>Tipo de operación de pedido que puede asignarse a un tipo de unidad comercial.</summary>
public class ComercialOperacionOpcion
{
    public string COD_CLASE_OPERACION { get; set; } = string.Empty;
    public string COD_TIPO_OPERACION { get; set; } = string.Empty;
    public string? DES_TIPO_OPERACION { get; set; }
}

public class ComercialTiposUnidadComercialInsertDto
{
    [Required] public string COD_TIPO_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    [Required] public string DES_TIPO_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    public bool FLG_MESA { get; set; }
    public bool FLG_STAND { get; set; }
    public bool FLG_LOCKER { get; set; }
    public bool FLG_HABITACION { get; set; }
    /// <summary>Bodega (storage).</summary>
    public bool FLG_STORAGE { get; set; }
    /// <summary>Reparto a domicilio (delivery).</summary>
    public bool FLG_DELIVERY { get; set; }
    /// <summary>Para llevar (to take home).</summary>
    public bool FLG_TO_TAKE_HOME { get; set; }
    public byte[]? IMG_PICTURE { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    /// <summary>Tipo de estado de los módulos de este tipo.</summary>
    public int? COD_TIPO_ESTADO { get; set; }
    /// <summary>Canal de venta (opcional): los dos juntos o ninguno.</summary>
    public int? NUM_UNIDAD_NEGOCIO { get; set; }
    public int? NUM_CANAL_VENTA { get; set; }
    /// <summary>Clase y tipo de operación de los pedidos (opcionales, juntos).</summary>
    public string? COD_CLASE_OPERACION { get; set; }
    public string? COD_TIPO_OPERACION { get; set; }
    public string? DES_BACKCOLOR { get; set; }
    public string? DES_FORECOLOR { get; set; }
    /// <summary>Unidad de pedidos por aplicación de delivery.</summary>
    public bool FLG_DELIVERY_APP { get; set; }
}

public class ComercialTiposUnidadComercialUpdateDto : ComercialTiposUnidadComercialInsertDto { }

public class ComercialTiposUnidadComercialSearchDto
{
    public string? Search { get; set; }
}
