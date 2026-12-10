using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Domain.Models.Administracion;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Programación de turnos (ADMINISTRACION.PROGRAMACION_ENTIDADES_TURNOS): consulta por rango, asignar, quitar y copiar un rango de fechas. Los errores de negocio (THROW 50000) vuelven como mensaje.</summary>
public class ProgramacionEntidadesTurnosRepository
{
    /// <summary>Deshace la transacción sin que un fallo del propio rollback (p. ej. la conexión ya se cayó) tape el error original.</summary>
    private static void RollbackSeguro(System.Data.IDbTransaction tx)
    {
        try { tx.Rollback(); }
        catch (InvalidOperationException) { /* la transacción ya terminó */ }
        catch (SqlException) { /* la conexión ya no existe: no hay nada que deshacer */ }
    }

    private readonly IDbConnectionFactory _db;
    public ProgramacionEntidadesTurnosRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ProgramacionTurno>> RangoAsync(DateTime desde, DateTime hasta, string? sucursal, string? zona, string? turno, decimal? entidad, string? search)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ProgramacionTurno>("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_RANGO",
            new { FEC_DESDE = desde.Date, FEC_HASTA = hasta.Date, COD_SUCURSAL = sucursal, COD_ZONIFICACION = zona, COD_TURNO = turno, COD_ENTIDAD = entidad, SEARCH = search },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ProgramacionTrabajador>> TrabajadoresAsync(int? cargo, string? sucursal, string? search, DateTime? desde = null, DateTime? hasta = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ProgramacionTrabajador>("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_TRABAJADORES",
            new { COD_CARGO = cargo, COD_SUCURSAL = sucursal, SEARCH = search, FEC_DESDE = desde?.Date, FEC_HASTA = (hasta ?? desde)?.Date }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Cajas para programar al cajero (de la sucursal y de la zona, si se indican; una caja sin zona sirve en cualquier zona de su sucursal). No usa el combo de Cajas: ese solo trae las de estado ACT y las cajas tienen estados de apertura (PEN, APE, CLO, LIQ).</summary>
    public async Task<IEnumerable<KonSolutionsApi.Common.ComboboxItem>> CajasAsync(string? sucursal, string? zona = null)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<KonSolutionsApi.Common.ComboboxItem>("SELECT COD_CAJA AS Id, DES_CAJA + ISNULL(N' (serie ' + NULLIF(CAST(NUM_SERIE AS NVARCHAR(20)), N'') + N')', N'') AS Texto FROM FINANZAS.CAJAS WHERE (@s IS NULL OR COD_SUCURSAL = @s) AND (@z IS NULL OR COD_ZONIFICACION IS NULL OR COD_ZONIFICACION = @z) ORDER BY DES_CAJA, COD_CAJA", new { s = string.IsNullOrWhiteSpace(sucursal) ? null : sucursal.Trim(), z = string.IsNullOrWhiteSpace(zona) ? null : zona.Trim() });
    }

    /// <summary>Líneas de producción por proceso (para los combos de la programación): se leen aquí para no depender del permiso ni del SP de la pantalla de Procesos-Líneas.</summary>
    public async Task<IEnumerable<ProgramacionLinea>> LineasAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ProgramacionLinea>("SELECT COD_PROCESO, COD_LINEA_PRODUCCION, DES_LINEA_PRODUCCION FROM PRODUCCION.PROCESOS_LINEAS ORDER BY COD_PROCESO, COD_LINEA_PRODUCCION");
    }

    public async Task<IEnumerable<ProgramacionRol>> RolesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ProgramacionRol>("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_ROLES", commandType: CommandType.StoredProcedure);
    }

    /// <summary>Asigna; devuelve null si salió bien o el mensaje de error.</summary>
    public async Task<string?> InsertAsync(ProgramacionTurnoClaveDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        try
        {
            await conn.ExecuteAsync("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_INSERT",
                new { d.COD_SUCURSAL, d.COD_ZONIFICACION, FEC_TURNO = d.FEC_TURNO.Date, d.COD_TURNO, d.COD_ENTIDAD_TRABAJADOR, d.COD_ALMACEN, d.COD_PROCESO, d.COD_LINEA_PRODUCCION, d.COD_CAJA, COD_USUARIO_REGISTRO = codUsuario, COD_ESTACION_REGISTRO = codEstacion },
                commandType: CommandType.StoredProcedure);
            return null;
        }
        catch (SqlException ex) { return ex.Message; }
    }

    public async Task<string?> DeleteAsync(ProgramacionTurnoClaveDto d)
    {
        using var conn = _db.CreateConnection();
        try
        {
            await conn.ExecuteAsync("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_DELETE",
                new { d.COD_SUCURSAL, d.COD_ZONIFICACION, FEC_TURNO = d.FEC_TURNO.Date, d.COD_TURNO, d.COD_ENTIDAD_TRABAJADOR }, commandType: CommandType.StoredProcedure);
            return null;
        }
        catch (SqlException ex) { return ex.Message; }
    }

    /// <summary>Quita y agrega en UNA transacción: si algo falla no se cambia nada. Devuelve null si salió bien o el mensaje de error.</summary>
    public async Task<string?> ModificarAsync(IEnumerable<ProgramacionTurnoClaveDto> quitar, IEnumerable<ProgramacionTurnoClaveDto> agregar, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        if (conn.State != ConnectionState.Open) conn.Open();   // la fábrica ya la entrega abierta
        using var tx = conn.BeginTransaction();
        try
        {
            foreach (var d in quitar)
                await conn.ExecuteAsync("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_DELETE",
                    new { d.COD_SUCURSAL, d.COD_ZONIFICACION, FEC_TURNO = d.FEC_TURNO.Date, d.COD_TURNO, d.COD_ENTIDAD_TRABAJADOR }, tx, commandType: CommandType.StoredProcedure);
            foreach (var d in agregar)
                await conn.ExecuteAsync("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_INSERT",
                    new { d.COD_SUCURSAL, d.COD_ZONIFICACION, FEC_TURNO = d.FEC_TURNO.Date, d.COD_TURNO, d.COD_ENTIDAD_TRABAJADOR, d.COD_ALMACEN, d.COD_PROCESO, d.COD_LINEA_PRODUCCION, d.COD_CAJA, COD_USUARIO_REGISTRO = codUsuario, COD_ESTACION_REGISTRO = codEstacion }, tx, commandType: CommandType.StoredProcedure);
            tx.Commit();
            return null;
        }
        catch (SqlException ex) { RollbackSeguro(tx); return ex.Message; }
        catch (Exception ex) { RollbackSeguro(tx); return ex.Message; }   // nunca debe escapar una excepcion y tumbar la peticion
    }

    public async Task<(ProgramacionCopiarResultado? Resultado, string? Error)> CopiarAsync(ProgramacionCopiarDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<ProgramacionCopiarResultado>("PROC_ADMINISTRACION_PROGRAMACION_ENTIDADES_TURNOS_COPIAR",
                new
                {
                    d.COD_SUCURSAL, COD_ZONIFICACION = string.IsNullOrWhiteSpace(d.COD_ZONIFICACION) ? null : d.COD_ZONIFICACION,
                    FEC_ORIGEN_DESDE = d.FEC_ORIGEN_DESDE.Date, FEC_ORIGEN_HASTA = d.FEC_ORIGEN_HASTA.Date, FEC_DESTINO_DESDE = d.FEC_DESTINO_DESDE.Date,
                    FEC_DESTINO_HASTA = d.FEC_DESTINO_HASTA?.Date, d.REEMPLAZAR, COD_USUARIO_REGISTRO = codUsuario, COD_ESTACION_REGISTRO = codEstacion
                }, commandType: CommandType.StoredProcedure);
            return (r ?? new ProgramacionCopiarResultado(), null);
        }
        catch (SqlException ex) { return (null, ex.Message); }
    }
}
