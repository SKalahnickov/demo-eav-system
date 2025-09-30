using System.Collections;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace Demo.EAV.System.Utils;

public static class AdditionalDataConverters
{
    private static readonly ConcurrentDictionary<(Type, Type), Delegate> _converters = new ConcurrentDictionary<(Type, Type), Delegate>();

    private static Dictionary<Type, Type> _typesCorrespondence = new Dictionary<Type, Type>()
    {
        { typeof(int?), typeof(long?) },
        { typeof(uint?), typeof(long?) },
        { typeof(short?), typeof(long?) },
        { typeof(bool?), typeof(long?) },
        { typeof(long?), typeof(long?) },
        { typeof(string), typeof(string) },
        { typeof(char?), typeof(string) },
        { typeof(DateTime?), typeof(DateTimeOffset?) },
        { typeof(DateTimeOffset?), typeof(DateTimeOffset?) },
        { typeof(Guid?), typeof(string) },
        { typeof(decimal?), typeof(decimal?) },
        { typeof(double?), typeof(decimal?) },
        { typeof(float?), typeof(decimal?) },

        { typeof(int), typeof(long?) },
        { typeof(uint), typeof(long?) },
        { typeof(short), typeof(long?) },
        { typeof(bool), typeof(long?) },
        { typeof(long), typeof(long?) },
        { typeof(char), typeof(string) },
        { typeof(DateTime), typeof(DateTimeOffset?) },
        { typeof(DateTimeOffset), typeof(DateTimeOffset?) },
        { typeof(Guid), typeof(string) },
        { typeof(decimal), typeof(decimal?) },
        { typeof(double), typeof(decimal?) },
        { typeof(float), typeof(decimal?) },
    };

    private static Dictionary<(Type, Type), MethodInfo>? _conversionMethods;

    public static (Type type, bool isArray) GetTypeInfo(Type runtimeType)
    {
        if (runtimeType == typeof(string))
            return (runtimeType, false);

        if (runtimeType.IsArray)
        {
            var internalType = runtimeType.GetElementType();
            return (internalType!, true);
        }

        if (runtimeType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(runtimeType))
        {
            var internalType = runtimeType.GetGenericArguments().Last();
            return (internalType, true);
        }

        return (runtimeType, false);
    }

    public static (Type type, bool isArray) GetDatabaseType(Type runtimeType)
    {
        var (type, isArray) = GetTypeInfo(runtimeType);

        if (_typesCorrespondence.TryGetValue(type, out var projection))
        {
            return (projection, isArray);
        }
        throw new InvalidCastException($"Projection to database type for type {runtimeType} is not set");
    }

    private static MethodInfo? GetConvestionMethod(Type sourceType, Type targetType)
    {
        if (_conversionMethods == null)
        {
            _conversionMethods = typeof(ConversionMethods).GetMethods(BindingFlags.Static | BindingFlags.Public)
                .Select(m => new
                {
                    Method = m,
                    Input = m.GetParameters().FirstOrDefault()?.ParameterType,
                    Output = m.ReturnParameter?.ParameterType
                })
                .Where(x => x.Input != null && x.Output != null)
                .GroupBy(x => (x.Input!, x.Output!))
                .Select(x => new
                {
                    x.Key,
                    Method = x.Select(y => y.Method)
                        .First()
                })
                .ToDictionary(x => x.Key, x => x.Method);
        }

        return _conversionMethods?.GetValueOrDefault((sourceType, targetType));
    }

    public static Delegate GetConverter(Type sourceType, Type targetType)
    {
        if (_converters.TryGetValue((sourceType, targetType), out var converter))
            return converter;

        var sourceParam = Expression.Parameter(sourceType, "t");
        var personalConversionMethod = GetConvestionMethod(sourceType, targetType);
        Expression body;

        // Handle boolean conversions explicitly
        if (sourceType == typeof(bool) && targetType == typeof(long?))
        {
            var method = typeof(ConversionMethods).GetMethod(nameof(ConversionMethods.BoolToLong))!;
            body = Expression.Call(null, method, sourceParam);
        }
        else if (sourceType == typeof(bool?) && targetType == typeof(long?))
        {
            var method = typeof(ConversionMethods).GetMethod(nameof(ConversionMethods.NullableBoolToLong))!;
            body = Expression.Call(null, method, sourceParam);
        }
        else if (sourceType == typeof(long?) && targetType == typeof(bool))
        {
            var method = typeof(ConversionMethods).GetMethod(nameof(ConversionMethods.LongToBool))!;
            body = Expression.Call(null, method, sourceParam);
        }
        else if (sourceType == typeof(long?) && targetType == typeof(bool?))
        {
            var method = typeof(ConversionMethods).GetMethod(nameof(ConversionMethods.LongToNullableBool))!;
            body = Expression.Call(null, method, sourceParam);
        }
        // First we need to fix DateTimeOffset.MinValue save
        else if ((sourceType == typeof(DateTimeOffset) || sourceType == typeof(DateTimeOffset?)) && personalConversionMethod != null)
        {
            body = Expression.Call(null, personalConversionMethod, sourceParam);
        }
        else if (sourceType == targetType)
        {
            body = sourceParam;
        }
        else if (personalConversionMethod != null)
        {
            body = Expression.Call(null, personalConversionMethod, sourceParam);
        }
        else
            body = Expression.Convert(sourceParam, targetType);

        var lambda = Expression.Lambda(body, new[] { sourceParam }).Compile();
        _converters.TryAdd((sourceType, targetType), lambda);

        return lambda;
    }
}

public static class ConversionMethods
{
    public static long? NullableBoolToLong(bool? value)
        => value == true ? 1 : 0;

    public static long? BoolToLong(bool value)
        => value == true ? 1 : 0;

    public static bool LongToBool(long? value)
        => value == 1;

    public static bool LongToNullableBool(long? value)
        => value == 1;

    public static string CharToString(char value)
        => value.ToString();

    public static string? NullableCharToString(char? value)
        => value?.ToString();

    public static char StringToChar(string value)
        => value?.FirstOrDefault() ?? ' ';

    public static char? StringToNullableChar(string value)
        => value?.FirstOrDefault();

    public static string? NullableGuidToString(Guid? value)
        => value?.ToString();

    public static string GuidToString(Guid value)
        => value.ToString();

    public static Guid? StringToGuid(string value)
        => Guid.TryParse(value, out var r) ? (Guid?)r : null;

    public static Guid StringToNullableGuid(string value)
        => Guid.TryParse(value, out var r) ? r : Guid.Empty;

    public static DateTimeOffset? DateNullableToNullable(DateTimeOffset? value)
        => value == DateTimeOffset.MinValue ? null : value;

    public static DateTimeOffset DateNullableToValue(DateTimeOffset? value)
        => value ?? DateTimeOffset.MinValue;

    public static DateTimeOffset? DateNullableToValue(DateTimeOffset value)
        => value == DateTimeOffset.MinValue ? null : value;
    
    /// <summary>
    /// Converts dictionary of mixed data to typed EAV entities
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="versionId">Version ID</param>
    /// <param name="data">Data dictionary</param>
    /// <param name="createdAt">Creation timestamp</param>
    /// <returns>Tuple of typed entity lists</returns>
    public static (
        List<Demo.EAV.System.Models.AdditionalDataString> stringItems,
        List<Demo.EAV.System.Models.AdditionalDataLong> longItems,
        List<Demo.EAV.System.Models.AdditionalDataDecimal> decimalItems,
        List<Demo.EAV.System.Models.AdditionalDataDate> dateItems
    ) ConvertToTypedData(long userId, long versionId, Dictionary<string, object> data, DateTime createdAt)
    {
        var stringItems = new List<Demo.EAV.System.Models.AdditionalDataString>();
        var longItems = new List<Demo.EAV.System.Models.AdditionalDataLong>();
        var decimalItems = new List<Demo.EAV.System.Models.AdditionalDataDecimal>();
        var dateItems = new List<Demo.EAV.System.Models.AdditionalDataDate>();

        foreach (var kvp in data)
        {
            var fieldName = kvp.Key;
            var value = kvp.Value;

            if (value == null)
                continue;

            switch (value)
            {
                case string stringValue:
                    stringItems.Add(new Demo.EAV.System.Models.AdditionalDataString
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = stringValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case long longValue:
                    longItems.Add(new Demo.EAV.System.Models.AdditionalDataLong
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = longValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case int intValue:
                    longItems.Add(new Demo.EAV.System.Models.AdditionalDataLong
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = intValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case decimal decimalValue:
                    decimalItems.Add(new Demo.EAV.System.Models.AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = decimalValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case double doubleValue:
                    decimalItems.Add(new Demo.EAV.System.Models.AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = (decimal)doubleValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case float floatValue:
                    decimalItems.Add(new Demo.EAV.System.Models.AdditionalDataDecimal
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = (decimal)floatValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case DateTime dateValue:
                    dateItems.Add(new Demo.EAV.System.Models.AdditionalDataDate
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = dateValue,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                case DateTimeOffset dateTimeOffsetValue:
                    dateItems.Add(new Demo.EAV.System.Models.AdditionalDataDate
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = dateTimeOffsetValue.DateTime,
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;

                default:
                    // Convert unknown types to string
                    stringItems.Add(new Demo.EAV.System.Models.AdditionalDataString
                    {
                        UserId = userId,
                        FieldName = fieldName,
                        FieldValue = value.ToString(),
                        VersionId = versionId,
                        CreatedAt = createdAt,
                        IsDeleted = false
                    });
                    break;
            }
        }

        return (stringItems, longItems, decimalItems, dateItems);
    }
}