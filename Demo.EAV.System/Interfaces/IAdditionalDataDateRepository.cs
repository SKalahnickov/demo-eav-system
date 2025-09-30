using Demo.EAV.System.Models;

namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Repository interface for additional data date fields
/// </summary>
public interface IAdditionalDataDateRepository
{
    /// <summary>
    /// Get user data for specific version
    /// </summary>
    Task<IEnumerable<AdditionalDataDate>> GetUserDataAsync(long userId, long versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all versions of user data
    /// </summary>
    Task<IEnumerable<AdditionalDataDate>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Save single data item
    /// </summary>
    Task SaveDataAsync(AdditionalDataDate data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Save multiple data items
    /// </summary>
    Task SaveDataBulkAsync(IEnumerable<AdditionalDataDate> dataList, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete specific field
    /// </summary>
    Task DeleteDataAsync(long userId, string fieldName, long versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get maximum version for user
    /// </summary>
    Task<long> GetMaxVersionAsync(long userId, CancellationToken cancellationToken = default);
}