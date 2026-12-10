using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;
namespace KonSolutionsApi.Infrastructure.Repositories;

public class TablasTiposMotivoRepository : ITablasTiposMotivoRepository
{
    private readonly IDbConnectionFactory _db;
    public TablasTiposMotivoRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<TablasTiposMotivo>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<TablasTiposMotivo>(SP.SCHEMAEstandar.TablasTiposMotivo.Showall, commandType: CommandType.StoredProcedure);
    }
    public async Task<TablasTiposMotivo?> ShowbyidAsync(string DES_TABLA)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<TablasTiposMotivo>(SP.SCHEMAEstandar.TablasTiposMotivo.Showbyid, new { DES_TABLA }, commandType: CommandType.StoredProcedure);
    }
    public async Task<IEnumerable<TablasTiposMotivo>> SearchAsync(TablasTiposMotivoSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<TablasTiposMotivo>(SP.SCHEMAEstandar.TablasTiposMotivo.Search, new { SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }
    public async Task<WriteResult> InsertAsync(TablasTiposMotivoInsertDto dto)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("DES_TABLA", dto.DES_TABLA);
        p.Add("COD_TIPO_MOTIVO", dto.COD_TIPO_MOTIVO);
try
    {
                var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.TablasTiposMotivo.Insert, p, commandType: CommandType.StoredProcedure);
        return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
    }
    catch (SqlException ex)
    {
        return new WriteResult
        {
            Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
            ErrorProcedure = SP.SCHEMAEstandar.TablasTiposMotivo.Insert,
            SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.TablasTiposMotivo.Insert, p)
        };
    }
}
    public async Task<WriteResult> DeleteAsync(string DES_TABLA)
    {
        using var conn = _db.CreateConnection();
try
    {
                var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.TablasTiposMotivo.Delete, new { DES_TABLA }, commandType: CommandType.StoredProcedure);
        return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
    }
    catch (SqlException ex)
    {
        return new WriteResult
        {
            Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
            ErrorProcedure = SP.SCHEMAEstandar.TablasTiposMotivo.Delete,
            SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.TablasTiposMotivo.Delete, new { DES_TABLA })
        };
    }
}

    public async Task<IEnumerable<TablaDisponible>> TablasDisponiblesAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<TablaDisponible>(
            "PROC_ENTORNO_TABLAS_TIPOS_MOTIVOS_TABLASDISPONIBLES", commandType: CommandType.StoredProcedure);
    }
}
