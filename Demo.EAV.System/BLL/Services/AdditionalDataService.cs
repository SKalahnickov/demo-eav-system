using Demo.EAV.System.Interfaces;
using Demo.EAV.System.Models;
using Demo.EAV.System.Models.Dto;
using Demo.EAV.System.Utils;
using Microsoft.Extensions.Logging;

namespace Demo.EAV.System.BLL.Services;

/// <summary>
/// Service for managing additional data with EAV pattern and versioning
/// </summary>
public class AdditionalDataService
{
    private readonly IAdditionalDataStringRepository _stringRepository;
    private readonly IAdditionalDataLongRepository _longRepository;
    private readonly IAdditionalDataDecimalRepository _decimalRepository;
    private readonly IAdditionalDataDateRepository _dateRepository;
    private readonly ILogger<AdditionalDataService> _logger;

    public AdditionalDataService(
        IAdditionalDataStringRepository stringRepository,
        IAdditionalDataLongRepository longRepository,
        IAdditionalDataDecimalRepository decimalRepository,
        IAdditionalDataDateRepository dateRepository,
        ILogger<AdditionalDataService> logger)
    {
        _stringRepository = stringRepository;
        _longRepository = longRepository;
        _decimalRepository = decimalRepository;
        _dateRepository = dateRepository;
        _logger = logger;
    }

    /// <summary>
    /// Get user's additional data for specific version
    /// </summary>
    public async Task<UserAdditionalDataDto?> GetUserDataAsync(long userId, long? versionId = null, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("User ID must be positive", nameof(userId));

        // If no version specified, get the latest
        if (!versionId.HasValue)
        {
            versionId = await GetLatestVersionAsync(userId, cancellationToken);
            if (versionId == 0)
                return null; // No data for user
        }

        var version = versionId.Value;

        // Get data from all repositories
        var stringData = await _stringRepository.GetUserDataAsync(userId, version, cancellationToken);
        var longData = await _longRepository.GetUserDataAsync(userId, version, cancellationToken);
        var decimalData = await _decimalRepository.GetUserDataAsync(userId, version, cancellationToken);
        var dateData = await _dateRepository.GetUserDataAsync(userId, version, cancellationToken);

        // Convert to unified data dictionary
        var data = new Dictionary<string, object>();
        
        foreach (var item in stringData)
            data[item.FieldName] = item.FieldValue ?? string.Empty;
        
        foreach (var item in longData)
            data[item.FieldName] = item.FieldValue;
        
        foreach (var item in decimalData)
            data[item.FieldName] = item.FieldValue;
        
        foreach (var item in dateData)
            data[item.FieldName] = item.FieldValue;

        if (!data.Any())
            return null;

        return new UserAdditionalDataDto
        {
            UserId = userId,
            VersionId = version,
            CreatedAt = GetLatestCreatedAt(stringData, longData, decimalData, dateData),
            Data = data
        };
    }

    /// <summary>
    /// Get all versions of user's additional data
    /// </summary>
    public async Task<IEnumerable<UserAdditionalDataDto>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("User ID must be positive", nameof(userId));

        // Get all data from repositories
        var stringData = await _stringRepository.GetUserVersionsAsync(userId, cancellationToken);
        var longData = await _longRepository.GetUserVersionsAsync(userId, cancellationToken);
        var decimalData = await _decimalRepository.GetUserVersionsAsync(userId, cancellationToken);
        var dateData = await _dateRepository.GetUserVersionsAsync(userId, cancellationToken);

        // Group by version
        var allVersions = stringData.Select(x => x.VersionId)
            .Union(longData.Select(x => x.VersionId))
            .Union(decimalData.Select(x => x.VersionId))
            .Union(dateData.Select(x => x.VersionId))
            .Distinct()
            .OrderBy(x => x);

        var result = new List<UserAdditionalDataDto>();

        foreach (var version in allVersions)
        {
            var versionStringData = stringData.Where(x => x.VersionId == version);
            var versionLongData = longData.Where(x => x.VersionId == version);
            var versionDecimalData = decimalData.Where(x => x.VersionId == version);
            var versionDateData = dateData.Where(x => x.VersionId == version);

            var data = new Dictionary<string, object>();
            
            foreach (var item in versionStringData)
                data[item.FieldName] = item.FieldValue ?? string.Empty;
            
            foreach (var item in versionLongData)
                data[item.FieldName] = item.FieldValue;
            
            foreach (var item in versionDecimalData)
                data[item.FieldName] = item.FieldValue;
            
            foreach (var item in versionDateData)
                data[item.FieldName] = item.FieldValue;

            result.Add(new UserAdditionalDataDto
            {
                UserId = userId,
                VersionId = version,
                CreatedAt = GetLatestCreatedAt(versionStringData, versionLongData, versionDecimalData, versionDateData),
                Data = data
            });
        }

        return result;
    }

    /// <summary>
    /// Save user's additional data (creates new version)
    /// </summary>
    public async Task<UserAdditionalDataDto> SaveUserDataAsync(long userId, Dictionary<string, object> data, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("User ID must be positive", nameof(userId));
        
        if (data == null || !data.Any())
            throw new ArgumentException("Data cannot be empty", nameof(data));

        // Get next version
        var nextVersion = await GetNextVersionAsync(userId, cancellationToken);
        var now = DateTime.UtcNow;

        // Convert and save data
        var stringItems = new List<AdditionalDataString>();
        var longItems = new List<AdditionalDataLong>();
        var decimalItems = new List<AdditionalDataDecimal>();
        var dateItems = new List<AdditionalDataDate>();

        // Convert data to typed entities
        foreach (var kvp in data)
        {
            var fieldName = kvp.Key;
            var value = kvp.Value;

            if (value == null)
                continue;

            switch (value)
            {
                case string stringValue:
                    stringItems.Add(new AdditionalDataString
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = stringValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case long longValue:
                    longItems.Add(new AdditionalDataLong
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = longValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case int intValue:
                    longItems.Add(new AdditionalDataLong
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = intValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case decimal decimalValue:
                    decimalItems.Add(new AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = decimalValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case double doubleValue:
                    decimalItems.Add(new AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = (decimal)doubleValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case float floatValue:
                    decimalItems.Add(new AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = (decimal)floatValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case DateTime dateValue:
                    dateItems.Add(new AdditionalDataDate
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = dateValue,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                case DateTimeOffset dateTimeOffsetValue:
                    dateItems.Add(new AdditionalDataDate
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = dateTimeOffsetValue.DateTime,
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;

                default:
                    // Convert unknown types to string
                    stringItems.Add(new AdditionalDataString
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = value.ToString(),
                        VersionId = nextVersion,
                        CreatedAt = now,
                        IsDeleted = false
                    });
                    break;
            }
        }

        if (stringItems.Any())
            await _stringRepository.SaveDataBulkAsync(stringItems, cancellationToken);
        
        if (longItems.Any())
            await _longRepository.SaveDataBulkAsync(longItems, cancellationToken);
        
        if (decimalItems.Any())
            await _decimalRepository.SaveDataBulkAsync(decimalItems, cancellationToken);
        
        if (dateItems.Any())
            await _dateRepository.SaveDataBulkAsync(dateItems, cancellationToken);

        _logger.LogInformation("Saved additional data for user {UserId}, version {VersionId}, fields: {FieldCount}", 
            userId, nextVersion, data.Count);

        return new UserAdditionalDataDto
        {
            UserId = userId,
            VersionId = nextVersion,
            CreatedAt = now,
            Data = data
        };
    }

    /// <summary>
    /// Merge additional data with existing user data
    /// </summary>
    public async Task<UserAdditionalDataDto> MergeUserDataAsync(long userId, Dictionary<string, object> newData, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("User ID must be positive", nameof(userId));
        
        if (newData == null || !newData.Any())
            throw new ArgumentException("New data cannot be empty", nameof(newData));

        // Get current data
        var currentData = await GetUserDataAsync(userId, null, cancellationToken);
        var existingData = currentData?.Data ?? new Dictionary<string, object>();

        // Merge data
        var mergedData = MergeUtils.MergeDictionaries(existingData, newData);

        // Save as new version
        return await SaveUserDataAsync(userId, mergedData, cancellationToken);
    }

    /// <summary>
    /// Delete specific field from user's data
    /// </summary>
    public async Task DeleteUserFieldAsync(long userId, string fieldName, long? versionId = null, CancellationToken cancellationToken = default)
    {
        if (userId <= 0)
            throw new ArgumentException("User ID must be positive", nameof(userId));
        
        if (string.IsNullOrWhiteSpace(fieldName))
            throw new ArgumentException("Field name cannot be empty", nameof(fieldName));

        // If no version specified, use latest
        if (!versionId.HasValue)
        {
            versionId = await GetLatestVersionAsync(userId, cancellationToken);
            if (versionId == 0)
                throw new KeyNotFoundException($"No data found for user {userId}");
        }

        var version = versionId.Value;

        // Try to delete from all repositories (only one should succeed)
        await _stringRepository.DeleteDataAsync(userId, fieldName, version, cancellationToken);
        await _longRepository.DeleteDataAsync(userId, fieldName, version, cancellationToken);
        await _decimalRepository.DeleteDataAsync(userId, fieldName, version, cancellationToken);
        await _dateRepository.DeleteDataAsync(userId, fieldName, version, cancellationToken);

        _logger.LogInformation("Deleted field {FieldName} for user {UserId}, version {VersionId}", 
            fieldName, userId, version);
    }

    private async Task<long> GetLatestVersionAsync(long userId, CancellationToken cancellationToken)
    {
        var stringMax = await _stringRepository.GetMaxVersionAsync(userId, cancellationToken);
        var longMax = await _longRepository.GetMaxVersionAsync(userId, cancellationToken);
        var decimalMax = await _decimalRepository.GetMaxVersionAsync(userId, cancellationToken);
        var dateMax = await _dateRepository.GetMaxVersionAsync(userId, cancellationToken);

        return Math.Max(Math.Max(stringMax, longMax), Math.Max(decimalMax, dateMax));
    }

    private async Task<long> GetNextVersionAsync(long userId, CancellationToken cancellationToken)
    {
        var latestVersion = await GetLatestVersionAsync(userId, cancellationToken);
        return latestVersion + 1;
    }

    private static DateTime GetLatestCreatedAt(
        IEnumerable<AdditionalDataString> stringData,
        IEnumerable<AdditionalDataLong> longData,
        IEnumerable<AdditionalDataDecimal> decimalData,
        IEnumerable<AdditionalDataDate> dateData)
    {
        var dates = new List<DateTime>();
        
        dates.AddRange(stringData.Select(x => x.CreatedAt));
        dates.AddRange(longData.Select(x => x.CreatedAt));
        dates.AddRange(decimalData.Select(x => x.CreatedAt));
        dates.AddRange(dateData.Select(x => x.CreatedAt));

        return dates.Any() ? dates.Max() : DateTime.UtcNow;
    }
}