namespace Demo.EAV.System.Models;

/// <summary>
/// Demo user entity to demonstrate EAV functionality
/// </summary>
public class User
{
    /// <summary>
    /// User's first name
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// User's last name  
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// User's email address
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// User's age
    /// </summary>
    public int? Age { get; set; }

    /// <summary>
    /// User's salary
    /// </summary>
    public decimal? Salary { get; set; }

    /// <summary>
    /// User's date of birth
    /// </summary>
    public DateTimeOffset? DateOfBirth { get; set; }

    /// <summary>
    /// Whether the user is active
    /// </summary>
    public bool? IsActive { get; set; }

    /// <summary>
    /// User's skills (array example)
    /// </summary>
    public string[]? Skills { get; set; }
}