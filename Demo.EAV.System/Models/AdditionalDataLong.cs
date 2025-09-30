namespace Demo.EAV.System.Models;

/// <summary>
/// Additional data entity for storing long values with versioning
/// </summary>
public class AdditionalDataLong
{
    /// <summary>
    /// User ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Field name
    /// </summary>
    public string FieldName { get; set; } = string.Empty;

    /// <summary>
    /// Field value (long)
    /// </summary>
    public long FieldValue { get; set; }

    /// <summary>
    /// Version ID for this data
    /// </summary>
    public long VersionId { get; set; }

    /// <summary>
    /// When this data was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Soft delete flag
    /// </summary>
    public bool IsDeleted { get; set; }
}