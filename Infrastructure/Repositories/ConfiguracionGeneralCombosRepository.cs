using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

/// <summary>Lista de grupos / familias / subfamilias que se comportan como combo (configuración general). Los combos de los catálogos de precios salen de aquí.</summary>
public class ConfiguracionGeneralCombosRepository
{
    private readonly IDbConnectionFactory _db;
    public ConfiguracionGeneralCombosRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<ConfiguracionGeneralCombo>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<ConfiguracionGeneralCombo>(SP.SCHEMAEstandar.ConfiguracionGeneralCombos.Showall, commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> InsertAsync(ConfiguracionGeneralComboInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_GRUPO_PRODUCTO", dto.COD_GRUPO_PRODUCTO);
        p.Add("COD_FAMILIA_PRODUCTO", dto.COD_FAMILIA_PRODUCTO);
        p.Add("COD_SUB_FAMILIA_PRODUCTO", dto.COD_SUB_FAMILIA_PRODUCTO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        return await Ejecutar(conn, SP.SCHEMAEstandar.ConfiguracionGeneralCombos.Insert, p);
    }

    public async Task<WriteResult> DeleteAsync(int num)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("NUM_COMBO_CLASIFICACION", num);
        return await Ejecutar(conn, SP.SCHEMAEstandar.ConfiguracionGeneralCombos.Delete, p);
    }

    private static async Task<WriteResult> Ejecutar(IDbConnection conn, string sp, DynamicParameters p)
    {
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(sp, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult { Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number, ErrorProcedure = sp, SqlSentence = SqlSentenceHelper.Build(sp, p) };
        }
    }
}
