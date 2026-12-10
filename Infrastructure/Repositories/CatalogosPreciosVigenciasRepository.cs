using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Domain.Models.Comercial;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Vigencias de los catálogos de precios (cuándo vale cada catálogo). Los errores de negocio (THROW 50000) vuelven como mensaje.</summary>
public class CatalogosPreciosVigenciasRepository
{
    private readonly IDbConnectionFactory _db;
    public CatalogosPreciosVigenciasRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<CatalogoVigencia>> PorCatalogoAsync(int catalogo)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogoVigencia>("PROC_COMERCIAL_CATALOGOS_PRECIOS_VIGENCIAS_POR_CATALOGO", new { NUM_CATALOGO_PRECIOS = catalogo }, commandType: CommandType.StoredProcedure);
    }

    /// <summary>Unidades de negocio, canales y subcanales (para el catálogo): se leen aquí para no depender del permiso de esas pantallas.</summary>
    public async Task<IEnumerable<CatalogoCanalOpcion>> CanalesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<CatalogoCanalOpcion>(
            "SELECT c.NUM_UNIDAD_NEGOCIO, u.DES_UNIDAD_NEGOCIO, c.NUM_CANAL_VENTA, c.DES_CANAL_VENTA, s.NUM_SUB_CANAL_VENTA, s.DES_SUB_CANAL_VENTA FROM COMERCIAL.CANALES_VENTA c LEFT JOIN COMERCIAL.UNIDADES_NEGOCIO u ON u.NUM_UNIDAD_NEGOCIO = c.NUM_UNIDAD_NEGOCIO " +
            "LEFT JOIN COMERCIAL.SUB_CANALES_VENTA s ON s.NUM_UNIDAD_NEGOCIO = c.NUM_UNIDAD_NEGOCIO AND s.NUM_CANAL_VENTA = c.NUM_CANAL_VENTA ORDER BY u.DES_UNIDAD_NEGOCIO, c.DES_CANAL_VENTA, s.NUM_SUB_CANAL_VENTA");
    }

    private static DynamicParameters Parametros(CatalogoVigenciaDto d, string codUsuario, string codEstacion, bool conId)
    {
        var p = new DynamicParameters();
        if (conId) p.Add("NUM_VIGENCIA", d.NUM_VIGENCIA);
        p.Add("NUM_CATALOGO_PRECIOS", d.NUM_CATALOGO_PRECIOS);
        p.Add("DES_VIGENCIA", d.DES_VIGENCIA);
        p.Add("FLG_LUNES", d.FLG_LUNES); p.Add("FLG_MARTES", d.FLG_MARTES); p.Add("FLG_MIERCOLES", d.FLG_MIERCOLES); p.Add("FLG_JUEVES", d.FLG_JUEVES);
        p.Add("FLG_VIERNES", d.FLG_VIERNES); p.Add("FLG_SABADO", d.FLG_SABADO); p.Add("FLG_DOMINGO", d.FLG_DOMINGO);
        p.Add("HOR_INICIO", d.HOR_INICIO, DbType.Time); p.Add("HOR_FINAL", d.HOR_FINAL, DbType.Time);
        p.Add("FEC_INICIO", d.FEC_INICIO?.Date, DbType.Date); p.Add("FEC_FINAL", d.FEC_FINAL?.Date, DbType.Date);
        p.Add("COD_MODO_FERIADO", string.IsNullOrWhiteSpace(d.COD_MODO_FERIADO) ? "T" : d.COD_MODO_FERIADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario); p.Add("COD_ESTACION_REGISTRO", codEstacion);
        return p;
    }

    /// <summary>Devuelve null si salió bien o el mensaje de error.</summary>
    public async Task<string?> GuardarAsync(CatalogoVigenciaDto d, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        try
        {
            var nuevo = d.NUM_VIGENCIA is null;
            await conn.ExecuteAsync(nuevo ? "PROC_COMERCIAL_CATALOGOS_PRECIOS_VIGENCIAS_INSERT" : "PROC_COMERCIAL_CATALOGOS_PRECIOS_VIGENCIAS_UPDATE",
                Parametros(d, codUsuario, codEstacion, !nuevo), commandType: CommandType.StoredProcedure);
            return null;
        }
        catch (SqlException ex) { return ex.Message; }
    }

    public async Task<string?> EliminarAsync(int vigencia)
    {
        using var conn = _db.CreateConnection();
        try { await conn.ExecuteAsync("PROC_COMERCIAL_CATALOGOS_PRECIOS_VIGENCIAS_DELETE", new { NUM_VIGENCIA = vigencia }, commandType: CommandType.StoredProcedure); return null; }
        catch (SqlException ex) { return ex.Message; }
    }
}
