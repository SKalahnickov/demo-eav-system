namespace Demo.EAV.System.Models;

/// <summary>
/// Additional data entity for storing decimal values with versioning
/// </summary>
public class AdditionalDataDecimal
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
    /// Field value (decimal)
    /// </summary>
    public decimal FieldValue { get; set; }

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