using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Seguridad;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class RolesUsuarioEmpresasRepository : IRolesUsuarioEmpresasRepository
{
    private readonly IDbConnectionFactory _db;
    public RolesUsuarioEmpresasRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<RolesUsuarioEmpresas>> ShowByRolAsync(string codRol)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<RolesUsuarioEmpresas>(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Showall, new { COD_ROL_USUARIO = codRol }, commandType: CommandType.StoredProcedure);
    }

    public async Task<RolesUsuarioEmpresas?> ShowbyidAsync(string COD_ROL_USUARIO, string COD_EMPRESA)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<RolesUsuarioEmpresas>(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Showbyid, new { COD_ROL_USUARIO = COD_ROL_USUARIO, COD_EMPRESA = COD_EMPRESA }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<RolesUsuarioEmpresas>> SearchAsync(RolesUsuarioEmpresasSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<RolesUsuarioEmpresas>(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Search, new { COD_ROL_USUARIO = dto.COD_ROL_USUARIO, SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> InsertAsync(RolesUsuarioEmpresasInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_ROL_USUARIO", dto.COD_ROL_USUARIO);
        p.Add("COD_EMPRESA", dto.COD_EMPRESA);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Insert, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMASeguridad.RolesUsuarioEmpresas.Insert,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Insert, p)
            };
        }
    }

    public async Task<WriteResult> DeleteAsync(string COD_ROL_USUARIO, string COD_EMPRESA)
    {
        using var conn = _db.CreateConnection();
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Delete, new { COD_ROL_USUARIO = COD_ROL_USUARIO, COD_EMPRESA = COD_EMPRESA }, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMASeguridad.RolesUsuarioEmpresas.Delete,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMASeguridad.RolesUsuarioEmpresas.Delete, new { COD_ROL_USUARIO = COD_ROL_USUARIO, COD_EMPRESA = COD_EMPRESA })
            };
        }
    }
}
