using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class ComercialUnidadesComercialesRepository : IComercialUnidadesComercialesRepository
{
    private readonly IDbConnectionFactory _db;
    public ComercialUnidadesComercialesRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ComercialUnidadesComerciales>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialUnidadesComerciales>(SP.SCHEMAComercial.UnidadesComerciales.Showall, commandType: CommandType.StoredProcedure);
    }

    public async Task<ComercialUnidadesComerciales?> ShowbyidAsync(short NUM_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ComercialUnidadesComerciales>(SP.SCHEMAComercial.UnidadesComerciales.Showbyid, new { NUM_UNIDAD_COMERCIAL }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ComboboxItem>> ShowcomboxAsync()
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAComercial.UnidadesComerciales.Showcombox, "NUM_UNIDAD_COMERCIAL", "DES_UNIDAD_COMERCIAL");
    }

    public async Task<IEnumerable<ComercialUnidadesComerciales>> SearchAsync(ComercialUnidadesComercialesSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialUnidadesComerciales>(SP.SCHEMAComercial.UnidadesComerciales.Search, new { SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Unidades de una zonificación con su posición y tamaño: las usan el plano de ubicación y la pantalla POS de restaurante.</summary>
    public async Task<IEnumerable<ComercialUnidadesComerciales>> PorZonaAsync(string COD_SUCURSAL, string COD_ZONIFICACION)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialUnidadesComerciales>(SP.SCHEMAComercial.UnidadesComerciales.PorZona, new { COD_SUCURSAL, COD_ZONIFICACION }, commandType: CommandType.StoredProcedure);
    }

    private static DynamicParameters Parametros(ComercialUnidadesComercialesInsertDto dto, string codUsuario, string codEstacion)
    {
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("DES_UNIDAD_COMERCIAL", dto.DES_UNIDAD_COMERCIAL);
        p.Add("COD_TIPO_UNIDAD_COMERCIAL", dto.COD_TIPO_UNIDAD_COMERCIAL);
        p.Add("COD_SUCURSAL", dto.COD_SUCURSAL);
        p.Add("COD_ZONIFICACION", dto.COD_ZONIFICACION);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        p.Add("CAN_CAPACIDAD", dto.CAN_CAPACIDAD);
        p.Add("IMG_PICTURE", dto.IMG_PICTURE, DbType.Binary);
        return p;
    }

    public async Task<WriteResult> InsertAsync(ComercialUnidadesComercialesInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = Parametros(dto, codUsuario, codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.Insert, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.Insert, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.Insert, p)
            };
        }
    }

    /// <summary>La ubicación en el plano NO viaja aquí: se fija con UbicarAsync (el SP la conserva y solo la borra si cambia la zonificación).</summary>
    public async Task<WriteResult> UpdateAsync(ComercialUnidadesComercialesUpdateDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = Parametros(dto, codUsuario, codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.Update, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.Update, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.Update, p)
            };
        }
    }

    public async Task<WriteResult> UbicarAsync(ComercialUnidadesComercialesUbicarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("NUM_POSICION_SUPERIOR", dto.NUM_POSICION_SUPERIOR);
        p.Add("NUM_POSICION_IZQUIERDA", dto.NUM_POSICION_IZQUIERDA);
        p.Add("NUM_LONGITUD_LARGO", dto.NUM_LONGITUD_LARGO);
        p.Add("NUM_LONGITUD_ANCHO", dto.NUM_LONGITUD_ANCHO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.Ubicar, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.Ubicar, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.Ubicar, p)
            };
        }
    }

    public async Task<WriteResult> DeleteAsync(short NUM_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", NUM_UNIDAD_COMERCIAL);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.Delete, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.Delete, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.Delete, p)
            };
        }
    }

    /// <summary>Zonificación cuyo plano se usa para ubicar las unidades de la zona dada: ella misma o su zona padre más cercana que tiene IMG_PLANO.</summary>
    public async Task<string?> ZonaPlanoAsync(string COD_SUCURSAL, string COD_ZONIFICACION)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<string>(SP.SCHEMAComercial.UnidadesComerciales.ZonaPlano, new { COD_SUCURSAL, COD_ZONIFICACION }, commandType: CommandType.StoredProcedure);
    }

    public async Task<ComercialLockerConfig?> LockerAsync(short NUM_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ComercialLockerConfig>(SP.SCHEMAComercial.UnidadesComerciales.LockerShowbyid, new { NUM_UNIDAD_COMERCIAL }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ComercialSubUnidad>> CasillerosAsync(short NUM_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialSubUnidad>(SP.SCHEMAComercial.UnidadesComerciales.CasillerosShow, new { NUM_UNIDAD_COMERCIAL }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Genera (reemplazando) todos los casilleros del locker. Solo para unidades de un tipo Locker.</summary>
    public async Task<WriteResult> GenerarCasillerosAsync(ComercialLockerGenerarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("NUM_FILAS", dto.NUM_FILAS);
        p.Add("NUM_COLUMNAS", dto.NUM_COLUMNAS);
        p.Add("COD_NOMENCLATURA_CASILLERO", dto.COD_NOMENCLATURA_CASILLERO);
        p.Add("VAL_ALTO_CENTIMETROS", dto.VAL_ALTO_CENTIMETROS);
        p.Add("NUM_LONGITUD_ANCHO", dto.NUM_LONGITUD_ANCHO);
        p.Add("NUM_LONGITUD_LARGO", dto.NUM_LONGITUD_LARGO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.CasillerosGenerar, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.CasillerosGenerar, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.CasillerosGenerar, p)
            };
        }
    }

    /// <summary>Edita la descripcion y el estado de una sub unidad (casillero).</summary>
    public async Task<WriteResult> ActualizarSubUnidadAsync(ComercialSubUnidadUpdateDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("COD_SUB_UNIDAD_COMERCIAL", dto.COD_SUB_UNIDAD_COMERCIAL);
        p.Add("DES_SUB_UNIDAD_COMERCIAL", dto.DES_SUB_UNIDAD_COMERCIAL);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.SubUnidadUpdate, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.SubUnidadUpdate, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.SubUnidadUpdate, p)
            };
        }
    }

    public async Task<WriteResult> QuitarCasillerosAsync(short NUM_UNIDAD_COMERCIAL, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_UNIDAD_COMERCIAL", NUM_UNIDAD_COMERCIAL);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.UnidadesComerciales.CasillerosQuitar, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.UnidadesComerciales.CasillerosQuitar, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.UnidadesComerciales.CasillerosQuitar, p)
            };
        }
    }
}
