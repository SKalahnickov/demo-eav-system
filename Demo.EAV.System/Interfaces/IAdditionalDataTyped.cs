namespace Demo.EAV.System.Interfaces;

/// <summary>
/// Typed interface for additional data entities with specific value type
/// </summary>
/// <typeparam name="TValue">Type of the value stored in this additional data</typeparam>
public interface IAdditionalData<TValue> : IAdditionalData
{
    /// <summary>
    /// The actual value stored for this property
    /// </summary>
    TValue? Value { get; set; }
}