using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Comercial;

/// <summary>COMERCIAL.UNIDADES_COMERCIALES: mesas, stands o lockers de una sucursal/zonificación. La ubicación en el plano
/// (NUM_POSICION_* y NUM_LONGITUD_*) va en CENTÍMETROS desde la esquina superior izquierda del plano de la zonificación.</summary>
public class ComercialUnidadesComerciales
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public string? DES_UNIDAD_COMERCIAL { get; set; }
    public string? COD_TIPO_UNIDAD_COMERCIAL { get; set; }
    public string? DES_TIPO_UNIDAD_COMERCIAL { get; set; }
    public bool FLG_MESA { get; set; }
    public bool FLG_STAND { get; set; }
    public bool FLG_LOCKER { get; set; }
    public bool FLG_HABITACION { get; set; }
    public bool FLG_STORAGE { get; set; }
    public bool FLG_DELIVERY { get; set; }
    public bool FLG_TO_TAKE_HOME { get; set; }
    public string? COD_SUCURSAL { get; set; }
    public string? DES_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    public string? DES_ZONIFICACION { get; set; }
    public int? NUM_POSICION_SUPERIOR { get; set; }
    public int? NUM_POSICION_IZQUIERDA { get; set; }
    public int? NUM_LONGITUD_LARGO { get; set; }
    public int? NUM_LONGITUD_ANCHO { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string? DES_ESTADO { get; set; }
    /// <summary>Unidad de medida de la capacidad (ESTANDAR.UNIDADES_MEDIDA) y capacidad en ella (ej. 4 personas).</summary>
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public string? DES_UNIDAD_MEDIDA { get; set; }
    public int? CAN_CAPACIDAD { get; set; }
    /// <summary>La listas solo indican si tiene imagen; la imagen viene en SHOWBYID y en por-zona (es la que se dibuja en el plano).</summary>
    public bool FLG_IMAGEN { get; set; }
    public byte[]? IMG_PICTURE { get; set; }
}

public class ComercialUnidadesComercialesInsertDto
{
    /// <summary>Vacío o 0 = el SP asigna el siguiente número.</summary>
    public short? NUM_UNIDAD_COMERCIAL { get; set; }
    [Required] public string DES_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    [Required] public string COD_TIPO_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    public string? COD_SUCURSAL { get; set; }
    public string? COD_ZONIFICACION { get; set; }
    public int? COD_TIPO_ESTADO { get; set; }
    public int? COD_ESTADO { get; set; }
    public string? COD_UNIDAD_MEDIDA { get; set; }
    public int? CAN_CAPACIDAD { get; set; }
    public byte[]? IMG_PICTURE { get; set; }
}

public class ComercialUnidadesComercialesUpdateDto : ComercialUnidadesComercialesInsertDto { }

/// <summary>Posición y tamaño en el plano (cm). Todo vacío = quitar la unidad del plano.</summary>
public class ComercialUnidadesComercialesUbicarDto
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public int? NUM_POSICION_SUPERIOR { get; set; }
    public int? NUM_POSICION_IZQUIERDA { get; set; }
    public int? NUM_LONGITUD_LARGO { get; set; }
    public int? NUM_LONGITUD_ANCHO { get; set; }
}

public class ComercialUnidadesComercialesSearchDto
{
    public string? Search { get; set; }
}

/// <summary>Configuración de un locker (casilleros generados). NUM_FILAS/NUM_COLUMNAS vacíos = aún sin casilleros.
/// COD_NOMENCLATURA_CASILLERO: LN = fila con letra y columna con número (A1); NL = fila con número y columna con letra (1A).</summary>
public class ComercialLockerConfig
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public string? DES_UNIDAD_COMERCIAL { get; set; }
    public string? COD_TIPO_UNIDAD_COMERCIAL { get; set; }
    public bool FLG_LOCKER { get; set; }
    public int? NUM_FILAS { get; set; }
    public int? NUM_COLUMNAS { get; set; }
    public string? COD_NOMENCLATURA_CASILLERO { get; set; }
    public int? VAL_ALTO_CENTIMETROS { get; set; }
    public int? NUM_LONGITUD_LARGO { get; set; }
    public int? NUM_LONGITUD_ANCHO { get; set; }
    public int NUM_CASILLEROS { get; set; }
}

/// <summary>Sub unidad (casillero) de un locker: COMERCIAL.SUB_UNIDADES_COMERCIALES. NUM_FILA / NUM_COLUMNA salen del codigo y de las columnas del locker.</summary>
public class ComercialSubUnidad
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public short COD_SUB_UNIDAD_COMERCIAL { get; set; }
    public string? DES_SUB_UNIDAD_COMERCIAL { get; set; }
    public short? COD_TIPO_ESTADO { get; set; }
    public short? COD_ESTADO { get; set; }
    public string? DES_ESTADO { get; set; }
    public int NUM_FILA { get; set; }
    public int NUM_COLUMNA { get; set; }
}

public class ComercialSubUnidadUpdateDto
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public short COD_SUB_UNIDAD_COMERCIAL { get; set; }
    [Required] public string DES_SUB_UNIDAD_COMERCIAL { get; set; } = string.Empty;
    public short? COD_TIPO_ESTADO { get; set; }
    public short? COD_ESTADO { get; set; }
}

public class ComercialLockerGenerarDto
{
    public short NUM_UNIDAD_COMERCIAL { get; set; }
    public int NUM_FILAS { get; set; }
    public int NUM_COLUMNAS { get; set; }
    [Required] public string COD_NOMENCLATURA_CASILLERO { get; set; } = "LN";
    public int? VAL_ALTO_CENTIMETROS { get; set; }
    public int? NUM_LONGITUD_ANCHO { get; set; }
    public int? NUM_LONGITUD_LARGO { get; set; }
}
