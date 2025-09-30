using System.ComponentModel.DataAnnotations;

namespace Demo.EAV.System.Models.Dto;

/// <summary>
/// Request DTO for saving user additional data
/// </summary>
public class SaveUserDataRequestDto
{
    /// <summary>
    /// Additional data fields to save
    /// </summary>
    [Required]
    public Dictionary<string, object> Data { get; set; } = new();
}

/// <summary>
/// DTO representing user's additional data with version information
/// </summary>
public class UserAdditionalDataDto
{
    /// <summary>
    /// User ID
    /// </summary>
    public long UserId { get; set; }

    /// <summary>
    /// Version ID
    /// </summary>
    public long VersionId { get; set; }

    /// <summary>
    /// Creation timestamp
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Additional data fields
    /// </summary>
    public Dictionary<string, object> Data { get; set; } = new();
}

/// <summary>
/// DTO for API error responses
/// </summary>
public class ErrorResponseDto
{
    /// <summary>
    /// Error message
    /// </summary>
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// Error details (optional)
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// Timestamp when error occurred
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// DTO for health check responses
/// </summary>
public class HealthResponseDto
{
    /// <summary>
    /// Service status
    /// </summary>
    public string Status { get; set; } = "Healthy";

    /// <summary>
    /// Check timestamp
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Service name
    /// </summary>
    public string Service { get; set; } = "EAV System API";
}