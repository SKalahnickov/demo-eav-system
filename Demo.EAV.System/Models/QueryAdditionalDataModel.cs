namespace Demo.EAV.System.Models;

/// <summary>
/// Query model for filtering additional data records
/// </summary>
public class QueryAdditionalDataModel
{
    /// <summary>
    /// Filter by specific record IDs
    /// </summary>
    public long[]? Ids { get; init; }

    /// <summary>
    /// Filter by entity IDs
    /// </summary>
    public long[]? EntityIds { get; init; }

    /// <summary>
    /// Filter by entity type names
    /// </summary>
    public string[]? Entities { get; init; }

    /// <summary>
    /// Filter by property names
    /// </summary>
    public string[]? Properties { get; init; }

    /// <summary>
    /// Filter by priority levels
    /// </summary>
    public long[]? Priorities { get; init; }

    /// <summary>
    /// Filter by creator user IDs
    /// </summary>
    public long[]? CreatedBies { get; init; }

    /// <summary>
    /// When true, returns only records with the highest priority for each entity+property combination
    /// When false, returns only records with priority = 0 (initial values)
    /// </summary>
    public bool TakeLastPriority { get; init; }

    /// <summary>
    /// Maximum number of records to return
    /// </summary>
    public int? Limit { get; init; }

    /// <summary>
    /// Number of records to skip (for pagination)
    /// </summary>
    public int? Offset { get; init; }

    /// <summary>
    /// Whether to lock the selected rows (FOR UPDATE)
    /// </summary>
    public bool DoLock { get; init; }
}