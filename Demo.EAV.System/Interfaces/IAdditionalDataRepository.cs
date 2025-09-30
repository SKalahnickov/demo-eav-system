using System.Transactions;
using Demo.EAV.System.Models;

namespace Demo.EAV.System.Interfaces;

public interface IAdditionalDataRepository
{
    Task<TData[]> Insert<TData>(TData[] models, long? userId, CancellationToken token)
        where TData: class, IAdditionalData;

    Task<(long TotalCount, TData[] Models)> Select<TData>(QueryAdditionalDataModel query, CancellationToken token)
        where TData: class, IAdditionalData;

    Task Update<TData>(TData[] models, long? userId, CancellationToken token)
        where TData: class, IAdditionalData;

    Task Delete<TData>(long[] ids, CancellationToken token)
        where TData: class, IAdditionalData;

    TransactionScope CreateTransactionScope();
}