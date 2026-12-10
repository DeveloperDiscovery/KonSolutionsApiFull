using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class CatalogosPreciosRepository : ICatalogosPreciosRepository
{
    private readonly IDbConnectionFactory _db;
    public CatalogosPreciosRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<CatalogosPrecios>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogosPrecios>(SP.SCHEMAComercial.CatalogosPrecios.Showall, commandType: CommandType.StoredProcedure);
    }

    public async Task<CatalogosPrecios?> ShowbyidAsync(int NUM_CATALOGO_PRECIOS)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<CatalogosPrecios>(SP.SCHEMAComercial.CatalogosPrecios.Showbyid, new { NUM_CATALOGO_PRECIOS = NUM_CATALOGO_PRECIOS }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ComboboxItem>> ShowcomboxAsync()
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAComercial.CatalogosPrecios.Showcombox, "NUM_CATALOGO_PRECIOS", "DES_CATALOGO_PRECIOS");
    }

    /// <summary>Temporadas de la entidad de la empresa (la de la configuracion general si no se indica).</summary>
    public async Task<IEnumerable<ComboboxItem>> TemporadasComboAsync(decimal? codEntidad)
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAComercial.CatalogosPrecios.TemporadasCombo, "NUM_TEMPORADA", "DES_TEMPORADA", new { COD_ENTIDAD = codEntidad });
    }

    /// <summary>Colecciones de una temporada de la entidad de la empresa.</summary>
    public async Task<IEnumerable<ComboboxItem>> ColeccionesComboAsync(short numTemporada, decimal? codEntidad)
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAComercial.CatalogosPrecios.ColeccionesCombo, "NUM_COLECCION", "DES_COLECCION", new { NUM_TEMPORADA = numTemporada, COD_ENTIDAD = codEntidad });
    }

    public async Task<IEnumerable<CatalogoClasificacion>> ClasificacionAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogoClasificacion>(SP.SCHEMAComercial.CatalogosPrecios.Clasificacion, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CatalogoProductoFiltro>> ProductosFiltroAsync(int numCatalogo, string? grupo, string? familia, string? subFamilia, string? tipoProducto, string? search)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogoProductoFiltro>(SP.SCHEMAComercial.CatalogosPrecios.ProductosFiltro,
            new { NUM_CATALOGO_PRECIOS = numCatalogo, COD_GRUPO_PRODUCTO = grupo, COD_FAMILIA_PRODUCTO = familia, COD_SUB_FAMILIA_PRODUCTO = subFamilia, COD_TIPO_PRODUCTO = tipoProducto, SEARCH = search },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> CopiarAsync(int numOrigen, CatalogoCopiarDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_CATALOGO_PRECIOS_ORIGEN", numOrigen);
        p.Add("DES_CATALOGO_PRECIOS", dto.DES_CATALOGO_PRECIOS);
        p.Add("PORCENTAJE_AJUSTE", dto.PORCENTAJE_AJUSTE);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.CatalogosPrecios.Copiar, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult { Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number, ErrorProcedure = SP.SCHEMAComercial.CatalogosPrecios.Copiar, SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.CatalogosPrecios.Copiar, p) };
        }
    }

    public async Task<IEnumerable<string>> ProductosComboAsync(int numCatalogo)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<string>(SP.SCHEMAComercial.CatalogosPrecios.DetalleProductosCombo, new { NUM_CATALOGO_PRECIOS = numCatalogo }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<CatalogoComboComponente>> ComboComponentesAsync(string codProducto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogoComboComponente>(SP.SCHEMAComercial.CatalogosPrecios.ComboComponentes, new { COD_PRODUCTO = codProducto }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Precio de un producto en un momento y lugar: catalogo base + promociones en cadena con el tope de descuento (dbo.PROC_COMERCIAL_PRECIO_RESOLVER).</summary>
    public async Task<PrecioResuelto> ResolverPrecioAsync(PrecioResolverDto dto)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_PRODUCTO", dto.COD_PRODUCTO);
        p.Add("FECHA_HORA", dto.FECHA_HORA);
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("NUM_UNIDAD_NEGOCIO", dto.NUM_UNIDAD_NEGOCIO);
        p.Add("NUM_CANAL_VENTA", dto.NUM_CANAL_VENTA);
        p.Add("COD_SUCURSAL", dto.COD_SUCURSAL);
        p.Add("COD_ZONIFICACION", dto.COD_ZONIFICACION);
        p.Add("COD_MONEDA", dto.COD_MONEDA);
        p.Add("MOSTRAR", true);
        p.Add("NUM_CATALOGO_BASE", dbType: DbType.Int32, direction: ParameterDirection.Output);
        p.Add("PRE_BASE", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 12, scale: 2);
        p.Add("PRE_FINAL", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 12, scale: 2);
        p.Add("VAL_DESCUENTO_TOTAL", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 12, scale: 2);
        p.Add("TAS_DESCUENTO_TOTAL", dbType: DbType.Decimal, direction: ParameterDirection.Output, precision: 8, scale: 3);
        p.Add("DES_PROMOCIONES", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);
        p.Add("FLG_TOPE", dbType: DbType.Boolean, direction: ParameterDirection.Output);
        var pasos = (await conn.QueryAsync<PrecioResueltoPaso>(SP.SCHEMAComercial.CatalogosPrecios.ResolverPrecio, p, commandType: CommandType.StoredProcedure)).ToList();
        return new PrecioResuelto
        {
            NUM_CATALOGO_BASE = p.Get<int?>("NUM_CATALOGO_BASE"), PRE_BASE = p.Get<decimal?>("PRE_BASE"), PRE_FINAL = p.Get<decimal?>("PRE_FINAL"),
            VAL_DESCUENTO_TOTAL = p.Get<decimal?>("VAL_DESCUENTO_TOTAL"), TAS_DESCUENTO_TOTAL = p.Get<decimal?>("TAS_DESCUENTO_TOTAL"),
            DES_PROMOCIONES = p.Get<string?>("DES_PROMOCIONES"), FLG_TOPE = p.Get<bool?>("FLG_TOPE") ?? false, PASOS = pasos
        };
    }

    public async Task<IEnumerable<CatalogosPrecios>> SearchAsync(CatalogosPreciosSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogosPrecios>(SP.SCHEMAComercial.CatalogosPrecios.Search, new { SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> InsertAsync(CatalogosPreciosInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_CATALOGO_PRECIOS", dto.NUM_CATALOGO_PRECIOS);
        p.Add("DES_CATALOGO_PRECIOS", dto.DES_CATALOGO_PRECIOS);
        p.Add("NUM_PERIODO_VENTAS", dto.NUM_PERIODO_VENTAS);
        p.Add("COD_TIPO_CATALOGO_PRECIO", dto.COD_TIPO_CATALOGO_PRECIO);
        p.Add("COD_MONEDA", dto.COD_MONEDA);
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("NUM_CANAL_VENTA", dto.NUM_CANAL_VENTA);
        p.Add("NUM_SUB_CANAL_VENTA", dto.NUM_SUB_CANAL_VENTA);
        p.Add("COD_ENTIDAD_EMPRESA", dto.COD_ENTIDAD_EMPRESA);
        p.Add("NUM_TEMPORADA", dto.NUM_TEMPORADA);
        p.Add("NUM_COLECCION", dto.NUM_COLECCION);
        p.Add("COD_SUCURSAL", dto.COD_SUCURSAL);
        p.Add("COD_ZONIFICACION", dto.COD_ZONIFICACION);
        p.Add("FLG_PROMOCION", dto.FLG_PROMOCION);
        p.Add("FLG_COMBINABLE", dto.FLG_COMBINABLE);
        p.Add("NUM_PRIORIDAD", dto.NUM_PRIORIDAD);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
try
    {
                var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.CatalogosPrecios.Insert, p, commandType: CommandType.StoredProcedure);
        return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
    }
    catch (SqlException ex)
    {
        return new WriteResult
        {
            Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
            ErrorProcedure = SP.SCHEMAComercial.CatalogosPrecios.Insert,
            SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.CatalogosPrecios.Insert, p)
        };
    }
}

    /// <summary>Modificación. Mismo contrato de parámetros que el alta.</summary>
    public async Task<WriteResult> UpdateAsync(CatalogosPreciosUpdateDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_CATALOGO_PRECIOS", dto.NUM_CATALOGO_PRECIOS);
        p.Add("DES_CATALOGO_PRECIOS", dto.DES_CATALOGO_PRECIOS);
        p.Add("NUM_PERIODO_VENTAS", dto.NUM_PERIODO_VENTAS);
        p.Add("COD_TIPO_CATALOGO_PRECIO", dto.COD_TIPO_CATALOGO_PRECIO);
        p.Add("COD_MONEDA", dto.COD_MONEDA);
        p.Add("NUM_UNIDAD_COMERCIAL", dto.NUM_UNIDAD_COMERCIAL);
        p.Add("NUM_CANAL_VENTA", dto.NUM_CANAL_VENTA);
        p.Add("NUM_SUB_CANAL_VENTA", dto.NUM_SUB_CANAL_VENTA);
        p.Add("COD_ENTIDAD_EMPRESA", dto.COD_ENTIDAD_EMPRESA);
        p.Add("NUM_TEMPORADA", dto.NUM_TEMPORADA);
        p.Add("NUM_COLECCION", dto.NUM_COLECCION);
        p.Add("COD_SUCURSAL", dto.COD_SUCURSAL);
        p.Add("COD_ZONIFICACION", dto.COD_ZONIFICACION);
        p.Add("FLG_PROMOCION", dto.FLG_PROMOCION);
        p.Add("FLG_COMBINABLE", dto.FLG_COMBINABLE);
        p.Add("NUM_PRIORIDAD", dto.NUM_PRIORIDAD);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
try
    {
                var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.CatalogosPrecios.Update, p, commandType: CommandType.StoredProcedure);
        return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
    }
    catch (SqlException ex)
    {
        return new WriteResult
        {
            Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
            ErrorProcedure = SP.SCHEMAComercial.CatalogosPrecios.Update,
            SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.CatalogosPrecios.Update, p)
        };
    }
}

    public async Task<WriteResult> DeleteAsync(int NUM_CATALOGO_PRECIOS)
    {
        using var conn = _db.CreateConnection();
try
    {
                var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAComercial.CatalogosPrecios.Delete, new { NUM_CATALOGO_PRECIOS = NUM_CATALOGO_PRECIOS }, commandType: CommandType.StoredProcedure);
        return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
    }
    catch (SqlException ex)
    {
        return new WriteResult
        {
            Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
            ErrorProcedure = SP.SCHEMAComercial.CatalogosPrecios.Delete,
            SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAComercial.CatalogosPrecios.Delete, new { NUM_CATALOGO_PRECIOS = NUM_CATALOGO_PRECIOS })
        };
    }
}

}