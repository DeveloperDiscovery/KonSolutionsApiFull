using System.ComponentModel.DataAnnotations;
namespace KonSolutionsApi.Domain.Models.Administracion;

/// <summary>Una asignación de ADMINISTRACION.PROGRAMACION_ENTIDADES_TURNOS con sus descripciones, el turno (horas) y los cargos y áreas del trabajador.</summary>
public class ProgramacionTurno
{
    public string COD_SUCURSAL { get; set; } = string.Empty;
    public string? DES_SUCURSAL { get; set; }
    public string COD_ZONIFICACION { get; set; } = string.Empty;
    public string? DES_ZONIFICACION { get; set; }
    public DateTime FEC_TURNO { get; set; }
    public string COD_TURNO { get; set; } = string.Empty;
    public string? DES_TURNO { get; set; }
    public TimeSpan? HOR_INICIO { get; set; }
    public TimeSpan? HOR_FINAL { get; set; }
    public decimal COD_ENTIDAD_TRABAJADOR { get; set; }
    public string? DES_NOMBRE_COMPLETO { get; set; }
    public string? COD_ALMACEN { get; set; }
    public string? DES_ALMACEN { get; set; }
    public string? COD_PROCESO { get; set; }
    public string? DES_PROCESO { get; set; }
    public string? COD_LINEA_PRODUCCION { get; set; }
    public string? DES_LINEA_PRODUCCION { get; set; }
    /// <summary>Caja del cajero programado (de ella sale la serie = punto de emision).</summary>
    public string? COD_CAJA { get; set; }
    public string? DES_CAJA { get; set; }
    public string? DES_CARGOS { get; set; }
    public string? DES_AREAS { get; set; }
}

/// <summary>Trabajador a elegir en la programación (entidad con cargo en AREAS_CARGOS_ENTIDADES).</summary>
public class ProgramacionTrabajador
{
    public decimal COD_ENTIDAD { get; set; }
    public string? DES_NOMBRE_COMPLETO { get; set; }
    public string? DES_CARGOS { get; set; }
    public string? DES_AREAS { get; set; }
    /// <summary>Su cargo es el de cajero de la configuración general: se programa con caja.</summary>
    public bool FLG_CAJERO { get; set; }
}

/// <summary>Rol (cargo por defecto de la configuración general): almacenero, cajero, mozo, cocinero, administrador, gerente general.</summary>
public class ProgramacionRol
{
    public string ROL { get; set; } = string.Empty;
    public int COD_CARGO { get; set; }
    public string? DES_CARGO { get; set; }
}

public class ProgramacionLinea
{
    public string COD_PROCESO { get; set; } = string.Empty;
    public string COD_LINEA_PRODUCCION { get; set; } = string.Empty;
    public string? DES_LINEA_PRODUCCION { get; set; }
}

public class ProgramacionTurnoClaveDto
{
    [Required] public string COD_SUCURSAL { get; set; } = string.Empty;
    [Required] public string COD_ZONIFICACION { get; set; } = string.Empty;
    [Required] public DateTime FEC_TURNO { get; set; }
    [Required] public string COD_TURNO { get; set; } = string.Empty;
    [Required] public decimal COD_ENTIDAD_TRABAJADOR { get; set; }
    /// <summary>Opcionales (aceptan NULL).</summary>
    public string? COD_ALMACEN { get; set; }
    public string? COD_PROCESO { get; set; }
    public string? COD_LINEA_PRODUCCION { get; set; }
    /// <summary>Solo el cajero lleva caja (obligatoria para él).</summary>
    public string? COD_CAJA { get; set; }
}

/// <summary>Quitar varias programaciones a la vez (todo o nada): eliminar un turno del día.</summary>
public class ProgramacionQuitarLoteDto
{
    [Required] public List<ProgramacionTurnoClaveDto> ITEMS { get; set; } = new();
}

/// <summary>Asignar varios trabajadores / fechas a la vez (todo o nada).</summary>
public class ProgramacionAsignarLoteDto
{
    [Required] public List<ProgramacionTurnoClaveDto> ITEMS { get; set; } = new();
}

/// <summary>Modificar un turno programado: lo que se quita y lo que se agrega, en una sola transacción (todo o nada).</summary>
public class ProgramacionModificarDto
{
    public List<ProgramacionTurnoClaveDto> QUITAR { get; set; } = new();
    public List<ProgramacionTurnoClaveDto> AGREGAR { get; set; } = new();
}

public class ProgramacionCopiarDto
{
    [Required] public string COD_SUCURSAL { get; set; } = string.Empty;
    public string? COD_ZONIFICACION { get; set; }
    [Required] public DateTime FEC_ORIGEN_DESDE { get; set; }
    [Required] public DateTime FEC_ORIGEN_HASTA { get; set; }
    [Required] public DateTime FEC_DESTINO_DESDE { get; set; }
    public DateTime? FEC_DESTINO_HASTA { get; set; }
    public bool REEMPLAZAR { get; set; }
}

public class ProgramacionCopiarResultado
{
    public string Estado { get; set; } = "OK";
    public int Copiados { get; set; }
    public int Omitidos { get; set; }
    public int Eliminados { get; set; }
}
