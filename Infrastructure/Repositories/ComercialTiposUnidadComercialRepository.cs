using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class ComercialTiposUnidadComercialRepository : IComercialTiposUnidadComercialRepository
{
    private readonly IDbConnectionFactory _db;
    public ComercialTiposUnidadComercialRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ComercialTiposUnidadComercial>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialTiposUnidadComercial>(SP.SCHEMAComercial.TiposUnidadComercial.Showall, commandType: CommandType.StoredProcedure);
    }

    public async Task<ComercialTiposUnidadComercial?> ShowbyidAsync(string COD_TIPO_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<ComercialTiposUnidadComercial>(SP.SCHEMAComercial.TiposUnidadComercial.Showbyid, new { COD_TIPO_UNIDAD_COMERCIAL }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Canales de venta con su unidad de negocio: se leen aquí para no depender del permiso de la pantalla de Canales de venta.</summary>
    public async Task<IEnumerable<ComercialCanalOpcion>> CanalesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialCanalOpcion>("SELECT c.NUM_UNIDAD_NEGOCIO, u.DES_UNIDAD_NEGOCIO, c.NUM_CANAL_VENTA, c.DES_CANAL_VENTA FROM COMERCIAL.CANALES_VENTA c LEFT JOIN COMERCIAL.UNIDADES_NEGOCIO u ON u.NUM_UNIDAD_NEGOCIO = c.NUM_UNIDAD_NEGOCIO ORDER BY u.DES_UNIDAD_NEGOCIO, c.DES_CANAL_VENTA");
    }

    /// <summary>Tipos de operación de pedido de venta (clase PEDBN) que se pueden asignar a un tipo de unidad.</summary>
    public async Task<IEnumerable<ComercialOperacionOpcion>> OperacionesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialOperacionOpcion>("SELECT COD_CLASE_OPERACION, COD_TIPO_OPERACION, DES_TIPO_OPERACION FROM ESTANDAR.TIPOS_OPERACION WHERE COD_CLASE_OPERACION = N'PEDBN' ORDER BY DES_TIPO_OPERACION");
    }

    public async Task<IEnumerable<ComboboxItem>> ShowcomboxAsync()
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAComercial.TiposUnidadComercial.Showcombox);
    }

    public async Task<IEnumerable<ComercialTiposUnidadComercial>> SearchAsync(ComercialTiposUnidadComercialSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ComercialTiposUnidadComercial>(SP.SCHEMAComercial.TiposUnidadComercial.Search, new { SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }

    private static DynamicParameters Parametros(ComercialTiposUnidadComercialInsertDto dto, string codUsuario, string codEstacion)
    {
        var p = new DynamicParameters();
        p.Add("COD_TIPO_UNIDAD_COMERCIAL", dto.COD_TIPO_UNIDAD_COMERCIAL);
        p.Add("DES_TIPO_UNIDAD_COMERCIAL", dto.DES_TIPO_UNIDAD_COMERCIAL);
        p.Add("FLG_MESA", dto.FLG_MESA);
        p.Add("FLG_STAND", dto.FLG_STAND);
        p.Add("FLG_LOCKER", dto.FLG_LOCKER);
        p.Add("FLG_HABITACION", dto.FLG_HABITACION);
        p.Add("FLG_STORAGE", dto.FLG_STORAGE);
        p.Add("FLG_DELIVERY", dto.FLG_DELIVERY);
        p.Add("FLG_TO_TAKE_HOME", dto.FLG_TO_TAKE_HOME);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("NUM_UNIDAD_NEGOCIO", dto.NUM_UNIDAD_NEGOCIO);
        p.Add("NUM_CANAL_VENTA", dto.NUM_CANAL_VENTA);
        p.Add("COD_CLASE_OPERACION", dto.COD_CLASE_OPERACION);
        p.Add("COD_TIPO_OPERACION", dto.COD_TIPO_OPERACION);
        p.Add("DES_BACKCOLOR", dto.DES_BACKCOLOR);
        p.Add("DES_FORECOLOR", dto.DES_FORECOLOR);
        p.Add("FLG_DELIVERY_APP", dto.FLG_DELIVERY_APP);
        p.Add("IMG_PICTURE", dto.IMG_PICTURE, DbType.Binary);
        p.Add("COD_UNIDAD_MEDIDA", dto.COD_UNIDAD_MEDIDA);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        return p;
    }

    public async Task<WriteResult> InsertAsync(ComercialTiposUnidadComercialInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = Parametros(dto, codUsuario, codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.TiposUnidadComercial.Insert, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.TiposUnidadComercial.Insert, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.TiposUnidadComercial.Insert, p)
            };
        }
    }

    public async Task<WriteResult> UpdateAsync(ComercialTiposUnidadComercialUpdateDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = Parametros(dto, codUsuario, codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.TiposUnidadComercial.Update, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.TiposUnidadComercial.Update, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.TiposUnidadComercial.Update, p)
            };
        }
    }

    public async Task<WriteResult> DeleteAsync(string COD_TIPO_UNIDAD_COMERCIAL)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_TIPO_UNIDAD_COMERCIAL", COD_TIPO_UNIDAD_COMERCIAL);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.TiposUnidadComercial.Delete, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAComercial.TiposUnidadComercial.Delete, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.TiposUnidadComercial.Delete, p)
            };
        }
    }
}
