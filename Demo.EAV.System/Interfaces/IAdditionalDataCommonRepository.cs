using Demo.EAV.System.Models;

namespace Demo.EAV.System.Interfaces;

public interface IAdditionalDataCommonRepository<TData>
    where TData: class, IAdditionalData
{
    Task<TData[]> Insert(TData[] models, long? userId, CancellationToken token);

    Task<(long TotalCount, TData[] Models)> Select(QueryAdditionalDataModel query, CancellationToken token);

    Task Update(TData[] models, long? userId, CancellationToken token);

    Task Delete(long[] ids, CancellationToken token);
}