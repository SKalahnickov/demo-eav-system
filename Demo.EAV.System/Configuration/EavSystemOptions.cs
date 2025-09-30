namespace Demo.EAV.System.Configuration;

/// <summary>
/// Configuration options for EAV System
/// </summary>
public class EavSystemOptions
{
    /// <summary>
    /// Section name in appsettings.json
    /// </summary>
    public const string SectionName = "EavSystem";

    /// <summary>
    /// Database connection string
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Enable field-level versioning
    /// </summary>
    public bool EnableVersioning { get; set; } = true;

    /// <summary>
    /// Maximum number of versions to keep per user
    /// </summary>
    public int MaxVersionsPerUser { get; set; } = 100;

    /// <summary>
    /// Default page size for queries
    /// </summary>
    public int DefaultPageSize { get; set; } = 50;
}