using Demo.EAV.System.Models.Dto;

namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Service interface for managing additional data with EAV pattern
/// </summary>
public interface IAdditionalDataService
{
    /// <summary>
    /// Get user's additional data for specific version
    /// </summary>
    Task<UserAdditionalDataDto?> GetUserDataAsync(long userId, long? versionId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all versions of user's additional data
    /// </summary>
    Task<IEnumerable<UserAdditionalDataDto>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Save user's additional data (creates new version)
    /// </summary>
    Task<UserAdditionalDataDto> SaveUserDataAsync(long userId, Dictionary<string, object> data, CancellationToken cancellationToken = default);

    /// <summary>
    /// Merge additional data with existing user data
    /// </summary>
    Task<UserAdditionalDataDto> MergeUserDataAsync(long userId, Dictionary<string, object> newData, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delete specific field from user's data
    /// </summary>
    Task DeleteUserFieldAsync(long userId, string fieldName, long? versionId = null, CancellationToken cancellationToken = default);
}