using Demo.EAV.System.Models;

namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Repository interface for additional data string fields
/// </summary>
public interface IAdditionalDataStringRepository
{
    /// <summary>
    /// Get user data for specific version
    /// </summary>
    Task<IEnumerable<AdditionalDataString>> GetUserDataAsync(long userId, long versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all versions of user data
    /// </summary>
    Task<IEnumerable<AdditionalDataString>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Save single data item
    /// </summary>
    Task SaveDataAsync(AdditionalDataString data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Save multiple data items
    /// </summary>
    Task SaveDataBulkAsync(IEnumerable<AdditionalDataString> dataList, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete specific field
    /// </summary>
    Task DeleteDataAsync(long userId, string fieldName, long versionId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get maximum version for user
    /// </summary>
    Task<long> GetMaxVersionAsync(long userId, CancellationToken cancellationToken = default);
}