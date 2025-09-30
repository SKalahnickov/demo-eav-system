using Demo.EAV.System.Interfaces;
using Demo.EAV.System.Models;
using System.Collections.Concurrent;

namespace Demo.EAV.System.Tests.MockRepositories;

/// <summary>
/// In-memory mock repository for additional data decimal fields
/// </summary>
public class AdditionalDataDecimalRepository : IAdditionalDataDecimalRepository
{
    private static readonly ConcurrentBag<AdditionalDataDecimal> _data = new();

    public Task<IEnumerable<AdditionalDataDecimal>> GetUserDataAsync(long userId, long versionId, CancellationToken cancellationToken = default)
    {
        var result = _data.Where(x => x.UserId == userId && x.VersionId == versionId && !x.IsDeleted);
        return Task.FromResult(result);
    }

    public Task<IEnumerable<AdditionalDataDecimal>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default)
    {
        var result = _data.Where(x => x.UserId == userId && !x.IsDeleted).OrderBy(x => x.VersionId).AsEnumerable();
        return Task.FromResult(result);
    }

    public Task SaveDataAsync(AdditionalDataDecimal data, CancellationToken cancellationToken = default)
    {
        // Remove existing data for same user/field/version
        var existing = _data.Where(x => x.UserId == data.UserId && x.FieldName == data.FieldName && x.VersionId == data.VersionId).ToList();
        foreach (var item in existing)
        {
            _data.TryTake(out _);
        }

        _data.Add(data);
        return Task.CompletedTask;
    }

    public Task SaveDataBulkAsync(IEnumerable<AdditionalDataDecimal> dataList, CancellationToken cancellationToken = default)
    {
        foreach (var data in dataList)
        {
            // Remove existing data for same user/field/version
            var existing = _data.Where(x => x.UserId == data.UserId && x.FieldName == data.FieldName && x.VersionId == data.VersionId).ToList();
            foreach (var item in existing)
            {
                _data.TryTake(out _);
            }

            _data.Add(data);
        }
        return Task.CompletedTask;
    }

    public Task DeleteDataAsync(long userId, string fieldName, long versionId, CancellationToken cancellationToken = default)
    {
        var toDelete = _data.Where(x => x.UserId == userId && x.FieldName == fieldName && x.VersionId == versionId).ToList();
        foreach (var item in toDelete)
        {
            item.IsDeleted = true;
        }
        return Task.CompletedTask;
    }

    public Task<long> GetMaxVersionAsync(long userId, CancellationToken cancellationToken = default)
    {
        var maxVersion = _data.Where(x => x.UserId == userId).Max(x => (long?)x.VersionId) ?? 0;
        return Task.FromResult(maxVersion);
    }
}