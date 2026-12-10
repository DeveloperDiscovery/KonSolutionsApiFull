using KonSolutionsApi.Common;
using KonSolutionsApi.Domain.Models.Logistica;

namespace KonSolutionsApi.Application.Interfaces;

public class ConsumoFiltro
{
    public string? CodSucursal { get; set; } public string? CodAlmacen { get; set; } public DateTime? Desde { get; set; } public DateTime? Hasta { get; set; } public string? CodTurno { get; set; }
    public int HorDesde { get; set; } = 0; public int HorHasta { get; set; } = 23; public string? CodTipo { get; set; }
    public string? CodGrupo { get; set; } public string? CodFamilia { get; set; } public string? CodSubFamilia { get; set; }
    public bool SoloPerecibles { get; set; } public bool IncluirOtros { get; set; } public int DiasBase { get; set; } = 14; public int DiasCubrir { get; set; } = 7; public bool MismoDiaSemana { get; set; }
}
public class PerecibilidadGuardarDto
{
    public string COD_NIVEL { get; set; } = "P"; public string? COD_GRUPO_PRODUCTO { get; set; } public string? COD_FAMILIA_PRODUCTO { get; set; } public string? COD_SUB_FAMILIA_PRODUCTO { get; set; } public string? COD_PRODUCTO { get; set; }
    public bool FLG_PERECIBLE { get; set; } public int? NUM_DIAS_VIDA_UTIL { get; set; }
}

public interface IConsumoDashboardRepository
{
    Task<ConsumoDashboard> DashboardAsync(ConsumoFiltro f);
    Task<List<Perecibilidad>> PerecibilidadAsync();
    Task<List<PerecibilidadClasificacion>> ClasificacionesAsync();
    Task<int> PerecibilidadGuardarAsync(PerecibilidadGuardarDto dto, string codUsuario, string codEstacion);
    Task PerecibilidadEliminarAsync(int numPerecibilidad);
}
public interface IConsumoDashboardService
{
    Task<ApiResponse<ConsumoDashboard>> DashboardAsync(ConsumoFiltro f);
    Task<ApiResponse<List<Perecibilidad>>> PerecibilidadAsync();
    Task<ApiResponse<List<PerecibilidadClasificacion>>> ClasificacionesAsync();
    Task<ApiResponse<int>> PerecibilidadGuardarAsync(PerecibilidadGuardarDto dto, string codUsuario, string codEstacion);
    Task<ApiResponse<bool>> PerecibilidadEliminarAsync(int numPerecibilidad);
}
