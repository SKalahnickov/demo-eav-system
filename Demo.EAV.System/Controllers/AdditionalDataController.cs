using Demo.EAV.System.BLL.Services;
using Demo.EAV.System.Models.Dto;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;

namespace Demo.EAV.System.Controllers;

/// <summary>
/// API controller for Entity-Attribute-Value operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
public class AdditionalDataController : ControllerBase
{
    private readonly AdditionalDataService _additionalDataService;
    private readonly ILogger<AdditionalDataController> _logger;

    public AdditionalDataController(
        AdditionalDataService additionalDataService,
        ILogger<AdditionalDataController> logger)
    {
        _additionalDataService = additionalDataService;
        _logger = logger;
    }

    /// <summary>
    /// Get user's additional data for specific version
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="versionId">Version ID (optional, if not provided - latest version will be used)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>User's additional data</returns>
    [HttpGet("users/{userId:long}")]
    [ProducesResponseType(typeof(UserAdditionalDataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserAdditionalDataDto>> GetUserData(
        long userId, 
        [FromQuery] long? versionId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var data = await _additionalDataService.GetUserDataAsync(userId, versionId, cancellationToken);
            
            if (data == null)
            {
                return NotFound($"No data found for user {userId}");
            }

            return Ok(data);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for user {UserId}, version {VersionId}", userId, versionId);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting data for user {UserId}, version {VersionId}", userId, versionId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Get all versions of user's additional data
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>All versions of user's additional data</returns>
    [HttpGet("users/{userId:long}/versions")]
    [ProducesResponseType(typeof(IEnumerable<UserAdditionalDataDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<UserAdditionalDataDto>>> GetUserVersions(
        long userId,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var versions = await _additionalDataService.GetUserVersionsAsync(userId, cancellationToken);
            return Ok(versions);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for user versions {UserId}", userId);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting versions for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Save user's additional data (creates new version)
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="request">Additional data to save</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created version info</returns>
    [HttpPost("users/{userId:long}")]
    [ProducesResponseType(typeof(UserAdditionalDataDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserAdditionalDataDto>> SaveUserData(
        long userId,
        [FromBody] SaveUserDataRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request?.Data == null)
            {
                return BadRequest("Data is required");
            }

            var result = await _additionalDataService.SaveUserDataAsync(userId, request.Data, cancellationToken);
            
            return CreatedAtAction(
                nameof(GetUserData), 
                new { userId = result.UserId, versionId = result.VersionId }, 
                result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for saving user {UserId} data", userId);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving data for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Merge additional data with existing user data
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="request">Additional data to merge</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Merged data result</returns>
    [HttpPatch("users/{userId:long}/merge")]
    [ProducesResponseType(typeof(UserAdditionalDataDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserAdditionalDataDto>> MergeUserData(
        long userId,
        [FromBody] SaveUserDataRequestDto request,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (request?.Data == null)
            {
                return BadRequest("Data is required");
            }

            var result = await _additionalDataService.MergeUserDataAsync(userId, request.Data, cancellationToken);
            
            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for merging user {UserId} data", userId);
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error merging data for user {UserId}", userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Delete specific field from user's data
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="fieldName">Field name to delete</param>
    /// <param name="versionId">Version ID (optional, if not provided - latest version will be used)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    [HttpDelete("users/{userId:long}/fields/{fieldName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteUserField(
        long userId,
        string fieldName,
        [FromQuery] long? versionId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                return BadRequest("Field name is required");
            }

            await _additionalDataService.DeleteUserFieldAsync(userId, fieldName, versionId, cancellationToken);
            
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request for deleting field {FieldName} for user {UserId}", fieldName, userId);
            return BadRequest(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Field {FieldName} not found for user {UserId}", fieldName, userId);
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting field {FieldName} for user {UserId}", fieldName, userId);
            return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
        }
    }

    /// <summary>
    /// Get health check information
    /// </summary>
    /// <returns>Health status</returns>
    [HttpGet("health")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public IActionResult GetHealth()
    {
        return Ok(new 
        { 
            Status = "Healthy", 
            Timestamp = DateTime.UtcNow,
            Service = "EAV System API"
        });
    }
}