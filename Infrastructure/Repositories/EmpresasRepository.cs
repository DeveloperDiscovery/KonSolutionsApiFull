using System.Data;
using Microsoft.Data.SqlClient;
using Dapper;
using KonSolutionsApi.Application.Interfaces;
using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Estandar;
using KonSolutionsApi.Infrastructure.Data;

namespace KonSolutionsApi.Infrastructure.Repositories;

public class EmpresasRepository : IEmpresasRepository
{
    private readonly IDbConnectionFactory _db;
    public EmpresasRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<Empresas>> ShowallAsync()
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<Empresas>(SP.SCHEMAEstandar.Empresas.Showall, commandType: CommandType.StoredProcedure);
    }

    public async Task<Empresas?> ShowbyidAsync(string COD_EMPRESA)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryFirstOrDefaultAsync<Empresas>(SP.SCHEMAEstandar.Empresas.Showbyid, new { COD_EMPRESA = COD_EMPRESA }, commandType: CommandType.StoredProcedure);
    }

    public async Task<IEnumerable<ComboboxItem>> ShowcomboxAsync()
    {
        using var conn = _db.CreateConnection();
        return await ComboboxReader.LeerAsync(conn, SP.SCHEMAEstandar.Empresas.Showcombox);
    }

    public async Task<IEnumerable<Empresas>> SearchAsync(EmpresasSearchDto dto)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<Empresas>(SP.SCHEMAEstandar.Empresas.Search, new { SEARCH = dto.Search }, commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> InsertAsync(EmpresasInsertDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_EMPRESA", dto.COD_EMPRESA);
        p.Add("DES_NOMBRE_EMPRESA", dto.DES_NOMBRE_EMPRESA);
        p.Add("COD_ENTIDAD", dto.COD_ENTIDAD);
        p.Add("NUM_DOCUMENTO_IDENTIDAD", dto.NUM_DOCUMENTO_IDENTIDAD);
        p.Add("DES_DOMICILIO_FISCAL", dto.DES_DOMICILIO_FISCAL);
        p.Add("DES_REFERENCIA_FISCAL", dto.DES_REFERENCIA_FISCAL);
        p.Add("COD_PAIS", dto.COD_PAIS);
        p.Add("COD_UBIGEO", dto.COD_UBIGEO);
        p.Add("COD_TIPO_EMPRESA", dto.COD_TIPO_EMPRESA);
        p.Add("COD_TIPO_AUTORIZACION_COMERCIAL", dto.COD_TIPO_AUTORIZACION_COMERCIAL);
        p.Add("IMG_LOGO_EMPRESA", dto.IMG_LOGO_EMPRESA);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.Empresas.Insert, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAEstandar.Empresas.Insert,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.Empresas.Insert, p)
            };
        }
    }

    public async Task<WriteResult> UpdateAsync(EmpresasUpdateDto dto, string codUsuario, string codEstacion)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_EMPRESA", dto.COD_EMPRESA);
        p.Add("DES_NOMBRE_EMPRESA", dto.DES_NOMBRE_EMPRESA);
        p.Add("COD_ENTIDAD", dto.COD_ENTIDAD);
        p.Add("NUM_DOCUMENTO_IDENTIDAD", dto.NUM_DOCUMENTO_IDENTIDAD);
        p.Add("DES_DOMICILIO_FISCAL", dto.DES_DOMICILIO_FISCAL);
        p.Add("DES_REFERENCIA_FISCAL", dto.DES_REFERENCIA_FISCAL);
        p.Add("COD_PAIS", dto.COD_PAIS);
        p.Add("COD_UBIGEO", dto.COD_UBIGEO);
        p.Add("COD_TIPO_EMPRESA", dto.COD_TIPO_EMPRESA);
        p.Add("COD_TIPO_AUTORIZACION_COMERCIAL", dto.COD_TIPO_AUTORIZACION_COMERCIAL);
        p.Add("IMG_LOGO_EMPRESA", dto.IMG_LOGO_EMPRESA);
        p.Add("COD_TIPO_ESTADO", dto.COD_TIPO_ESTADO);
        p.Add("COD_ESTADO", dto.COD_ESTADO);
        p.Add("COD_USUARIO_REGISTRO", codUsuario);
        p.Add("COD_ESTACION_REGISTRO", codEstacion);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.Empresas.Update, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAEstandar.Empresas.Update,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.Empresas.Update, p)
            };
        }
    }

    public async Task<WriteResult> DeleteAsync(string COD_EMPRESA)
    {
        using var conn = _db.CreateConnection();
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.Empresas.Delete, new { COD_EMPRESA = COD_EMPRESA }, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAEstandar.Empresas.Delete,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.Empresas.Delete, new { COD_EMPRESA = COD_EMPRESA })
            };
        }
    }
}

public class EmpresasDominiosCorreoRepository : IEmpresasDominiosCorreoRepository
{
    private readonly IDbConnectionFactory _db;
    public EmpresasDominiosCorreoRepository(IDbConnectionFactory db) => _db = db;

    public async Task<IEnumerable<EmpresasDominiosCorreo>> ShowbyempresaAsync(string COD_EMPRESA)
    {
        using var conn = _db.CreateConnection();
        return await conn.QueryAsync<EmpresasDominiosCorreo>(SP.SCHEMAEstandar.EmpresasDominiosCorreo.Showbyempresa, new { COD_EMPRESA = COD_EMPRESA }, commandType: CommandType.StoredProcedure);
    }

    public async Task<WriteResult> InsertAsync(EmpresasDominiosCorreoInsertDto dto)
    {
        using var conn = _db.CreateConnection();
        var p = new DynamicParameters();
        p.Add("COD_EMPRESA", dto.COD_EMPRESA);
        p.Add("DES_DOMINIO_EMPRESA", dto.DES_DOMINIO_EMPRESA);
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.EmpresasDominiosCorreo.Insert, p, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAEstandar.EmpresasDominiosCorreo.Insert,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.EmpresasDominiosCorreo.Insert, p)
            };
        }
    }

    public async Task<WriteResult> DeleteAsync(int COD_EMPRESA_DOMINIO)
    {
        using var conn = _db.CreateConnection();
        try
        {
            var r = await conn.QueryFirstOrDefaultAsync<WriteResult>(SP.SCHEMAEstandar.EmpresasDominiosCorreo.Delete, new { COD_EMPRESA_DOMINIO = COD_EMPRESA_DOMINIO }, commandType: CommandType.StoredProcedure);
            return r ?? new WriteResult { Estado = "OK", AffectedRows = 1 };
        }
        catch (SqlException ex)
        {
            return new WriteResult
            {
                Estado = "ERROR", Mensaje = ex.Message, ErrorNumber = ex.Number,
                ErrorProcedure = SP.SCHEMAEstandar.EmpresasDominiosCorreo.Delete,
                SqlSentence = SqlSentenceHelper.Build(SP.SCHEMAEstandar.EmpresasDominiosCorreo.Delete, new { COD_EMPRESA_DOMINIO = COD_EMPRESA_DOMINIO })
            };
        }
    }
}
