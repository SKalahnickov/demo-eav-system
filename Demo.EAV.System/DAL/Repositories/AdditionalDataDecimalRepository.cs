using Demo.EAV.System.Configuration;
using Demo.EAV.System.Interfaces;
using Demo.EAV.System.Models;
using Dapper;
using Microsoft.Extensions.Options;
using Npgsql;

namespace Demo.EAV.System.DAL.Repositories;

/// <summary>
/// PostgreSQL repository for additional data decimal fields
/// </summary>
public class AdditionalDataDecimalRepository : IAdditionalDataDecimalRepository
{
    private readonly string _connectionString;

    public AdditionalDataDecimalRepository(IOptions<EavSystemOptions> options)
    {
        _connectionString = options.Value.ConnectionString;
    }

    public async Task<IEnumerable<AdditionalDataDecimal>> GetUserDataAsync(long userId, long versionId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT 
                user_id as UserId,
                field_name as FieldName,
                field_value as FieldValue,
                version_id as VersionId,
                created_at as CreatedAt,
                is_deleted as IsDeleted
            FROM additional_data_decimal 
            WHERE user_id = @UserId 
                AND version_id = @VersionId
                AND is_deleted = false";

        using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QueryAsync<AdditionalDataDecimal>(sql, new { UserId = userId, VersionId = versionId });
    }

    public async Task<IEnumerable<AdditionalDataDecimal>> GetUserVersionsAsync(long userId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT 
                user_id as UserId,
                field_name as FieldName,
                field_value as FieldValue,
                version_id as VersionId,
                created_at as CreatedAt,
                is_deleted as IsDeleted
            FROM additional_data_decimal 
            WHERE user_id = @UserId
            ORDER BY version_id, field_name";

        using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QueryAsync<AdditionalDataDecimal>(sql, new { UserId = userId });
    }

    public async Task SaveDataAsync(AdditionalDataDecimal data, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO additional_data_decimal 
            (user_id, field_name, field_value, version_id, created_at, is_deleted)
            VALUES 
            (@UserId, @FieldName, @FieldValue, @VersionId, @CreatedAt, @IsDeleted)
            ON CONFLICT (user_id, field_name, version_id) 
            DO UPDATE SET 
                field_value = EXCLUDED.field_value,
                created_at = EXCLUDED.created_at,
                is_deleted = EXCLUDED.is_deleted";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, data);
    }

    public async Task SaveDataBulkAsync(IEnumerable<AdditionalDataDecimal> dataList, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            INSERT INTO additional_data_decimal 
            (user_id, field_name, field_value, version_id, created_at, is_deleted)
            VALUES 
            (@UserId, @FieldName, @FieldValue, @VersionId, @CreatedAt, @IsDeleted)
            ON CONFLICT (user_id, field_name, version_id) 
            DO UPDATE SET 
                field_value = EXCLUDED.field_value,
                created_at = EXCLUDED.created_at,
                is_deleted = EXCLUDED.is_deleted";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, dataList);
    }

    public async Task DeleteDataAsync(long userId, string fieldName, long versionId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            UPDATE additional_data_decimal 
            SET is_deleted = true 
            WHERE user_id = @UserId 
                AND field_name = @FieldName 
                AND version_id = @VersionId";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, new { UserId = userId, FieldName = fieldName, VersionId = versionId });
    }

    public async Task<long> GetMaxVersionAsync(long userId, CancellationToken cancellationToken = default)
    {
        const string sql = @"
            SELECT COALESCE(MAX(version_id), 0) 
            FROM additional_data_decimal 
            WHERE user_id = @UserId";

        using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QuerySingleAsync<long>(sql, new { UserId = userId });
    }
}