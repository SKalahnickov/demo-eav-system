namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Base interface for all additional data entities
/// </summary>
public interface IAdditionalData
{
    /// <summary>
    /// Unique identifier for the additional data record
    /// </summary>
    long Id { get; set; }

    /// <summary>
    /// Identifier of the entity this additional data belongs to
    /// </summary>
    long EntityId { get; set; }

    /// <summary>
    /// Name of the entity type (e.g., "User", "Order")
    /// </summary>
    string Entity { get; set; }

    /// <summary>
    /// Name of the property this data represents
    /// </summary>
    string Property { get; set; }

    /// <summary>
    /// Priority level for versioning (0 = initial, higher = newer versions)
    /// </summary>
    long? Priority { get; set; }

    /// <summary>
    /// User ID who created this record
    /// </summary>
    long? CreatedBy { get; set; }

    /// <summary>
    /// Timestamp when the record was created
    /// </summary>
    DateTimeOffset CreatedAt { get; set; }

    /// <summary>
    /// User ID who last updated this record
    /// </summary>
    long? UpdatedBy { get; set; }

    /// <summary>
    /// Timestamp when the record was last updated
    /// </summary>
    DateTimeOffset UpdatedAt { get; set; }
}