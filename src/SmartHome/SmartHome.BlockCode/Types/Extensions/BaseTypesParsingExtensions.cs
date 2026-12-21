using System.Diagnostics.CodeAnalysis;

namespace SmartHome.BlockCode.Types.Extensions;

/// <summary>
///     The base types parsing extensions.
/// </summary>
public static class BaseTypesParsingExtensions
{
    /// <summary>
    ///     Tries to parse <paramref name="value" /> to <typeparamref name="T" />.
    /// </summary>
    /// <param name="value">The source value.</param>
    /// <param name="result">The result.</param>
    /// <typeparam name="T">The enum.</typeparam>
    /// <returns>true if parsed successfully; otherwise false.</returns>
    public static bool TryParseFlags<T>([NotNullWhen(true)] this ulong? value, out T result) where T : struct, Enum
    {
        result = default;
        if (!value.HasValue)
        {
            return false;
        }

        var allFlagsMask = Enum.GetValues<T>()
            .Aggregate<T, ulong>(0, (current, flag) => current | Convert.ToUInt64(flag));

        if ((value & ~allFlagsMask) != 0)
        {
            return false;
        }

        result = (T)Enum.ToObject(typeof(T), value);
        return true;
    }
}