using System.Transactions;

namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Base interface for all database repositories
/// </summary>
public interface IDbRepository
{
    /// <summary>
    /// Creates a new transaction scope for database operations
    /// </summary>
    TransactionScope CreateTransactionScope();
}