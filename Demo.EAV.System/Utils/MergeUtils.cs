using System.Linq.Expressions;
using System.Reflection;

namespace Demo.EAV.System.Utils;

/// <summary>
/// Utility class for merging objects with priority-based logic
/// </summary>
public static class MergeUtils
{
    /// <summary>
    /// Builds a compiled function that merges two objects of the same type
    /// The merge strategy prioritizes non-empty values from the first object,
    /// falling back to the second object for empty/null values
    /// </summary>
    /// <typeparam name="T">Type of objects to merge</typeparam>
    /// <returns>Compiled merge function</returns>
    public static Func<T, T, T> BuildMergeFunc<T>()
    {
        var param1 = Expression.Parameter(typeof(T), "data1");
        var param2 = Expression.Parameter(typeof(T), "data2");

        var constructor = typeof(T).GetConstructor(BindingFlags.Public | BindingFlags.Instance, Array.Empty<Type>());
        var newCall = Expression.New(constructor!);
        var newEntity = Expression.Variable(typeof(T), "merged");
        var assignNewEntity = Expression.Assign(newEntity, newCall);
        var allProps = typeof(T).GetProperties(BindingFlags.Instance | BindingFlags.Public);
        var mergeAnyMethod = typeof(MergeUtils).GetMethod(nameof(MergeData), BindingFlags.Static | BindingFlags.NonPublic)!;
        var mergeStringMethod = typeof(MergeUtils).GetMethod(nameof(MergeStrings), BindingFlags.Static | BindingFlags.NonPublic)!;

        var assignments = new List<Expression> { assignNewEntity };

        foreach (var prop in allProps)
        {
            var get1 = Expression.MakeMemberAccess(param1, prop);
            var get2 = Expression.MakeMemberAccess(param2, prop);

            var method = prop.PropertyType == typeof(string)
                ? mergeStringMethod
                : mergeAnyMethod.MakeGenericMethod(prop.PropertyType);

            var result = Expression.Call(method, get1, get2);
            var set = Expression.MakeMemberAccess(newEntity, prop);
            var assign = Expression.Assign(set, result);
            assignments.Add(assign);
        }

        assignments.Add(newEntity);
        var block = Expression.Block(typeof(T), new[] { newEntity }, assignments);

        var lambda = Expression.Lambda<Func<T, T, T>>(block, param1, param2);
        return lambda.Compile();
    }

    /// <summary>
    /// Merges two values, prioritizing non-default values from the first parameter
    /// </summary>
    private static T MergeData<T>(T value1, T value2)
        => value1?.Equals(default(T)) ?? true ? value2 : value1;

    /// <summary>
    /// Merges two strings, prioritizing non-empty values from the first parameter
    /// </summary>
    private static string MergeStrings(string value1, string value2)
        => string.IsNullOrWhiteSpace(value1) ? value2 : value1;

    /// <summary>
    /// Merges two dictionaries, with newData taking precedence over existingData
    /// </summary>
    /// <param name="existingData">Existing data dictionary</param>
    /// <param name="newData">New data dictionary to merge</param>
    /// <returns>Merged dictionary</returns>
    public static Dictionary<string, object> MergeDictionaries(Dictionary<string, object> existingData, Dictionary<string, object> newData)
    {
        var result = new Dictionary<string, object>(existingData);
        
        foreach (var kvp in newData)
        {
            result[kvp.Key] = kvp.Value;
        }
        
        return result;
    }
}