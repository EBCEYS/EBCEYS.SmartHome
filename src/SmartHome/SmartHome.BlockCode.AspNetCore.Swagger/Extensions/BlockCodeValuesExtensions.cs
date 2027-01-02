using System.Text;
using JetBrains.Annotations;
using SmartHome.BlockCode.AspNetCore.Swagger.Attributes;
using SmartHome.BlockCode.Exception;
using SmartHome.BlockCode.Parsing.Parser;
using SmartHome.BlockCode.Types.Values;

namespace SmartHome.BlockCode.AspNetCore.Swagger.Extensions;

/// <summary>
///     The block code values extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeValuesExtensions
{
    private static readonly BlockCodeParser Parser = new(new BlockCodeParserOptions
    {
        CacheSize = 100,
        UseCache = true
    });

    extension(Type type)
    {
        /// <summary>
        ///     Gets the value example for specified type.
        /// </summary>
        /// <returns>The string with value example.</returns>
        /// <remarks>
        ///     The supported types:<br />
        ///     1. <see cref="BlockCodeNumber" /><br />
        ///     2. <see cref="BlockCodeBit" /><br />
        ///     3. <see cref="BlockCodeBoolean" /><br />
        ///     4. <see cref="BlockCodeBytes" /><br />
        /// </remarks>
        /// <exception cref="NotSupportedException">If not supported type received.</exception>
        public string GetValueExample()
        {
            if (type == typeof(BlockCodeNumber))
            {
                return BlockCodeNumber.GetExampleValue();
            }

            if (type == typeof(BlockCodeBit))
            {
                return BlockCodeBit.GetExampleValue();
            }

            if (type == typeof(BlockCodeBoolean))
            {
                return BlockCodeBoolean.GetExampleValue();
            }

            if (type == typeof(BlockCodeBytes))
            {
                return BlockCodeBytes.GetExampleValue();
            }

            throw new NotSupportedException($"The type {type} is not supported.");
        }

        /// <summary>
        ///     Generates the block-code example for specified type.
        /// </summary>
        /// <returns>The string with example.</returns>
        public string GenerateExample()
        {
            var errs = Parser.ParseType(type, out var dataProps, out var valueProps);
            ThrowIfError(errs);
            var sb = new StringBuilder();
            foreach (var val in valueProps)
            {
                sb.AppendLine($"{val.Name}={type.GetValueExample()};\n");
            }

            foreach (var data in dataProps)
            {
                var headers =
                    data.Attributes.FirstOrDefault(x => x is DataBlockHeadersExample) is DataBlockHeadersExample example
                        ? $" {string.Join(" ", example.Example.Select(h => $"{h.Key}={h.Value}")).Trim()}"
                        : string.Empty;
                sb.AppendLine($"[{data.Name}{headers}]");
                Parser.ParseType(data.Type, out _, out var valProps);
                foreach (var val in valProps)
                {
                    sb.AppendLine($"{val.Name}={type.GetValueExample()};\n");
                }
            }

            return sb.ToString();
        }
    }

    private static void ThrowIfError(BlockCodeValidationResult[] validationResult)
    {
        if (validationResult is { Length: > 0 }
            && validationResult.Any(x => x.Criticality is not EBlockCodeValidationCrit.Normal))
        {
            throw new BlockCodeSerializerException(validationResult);
        }
    }
}

/// <summary>
///     The block code values extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeNumberExtensions
{
    extension(BlockCodeNumber)
    {
        /// <summary>
        ///     Gets the value example of <see cref="BlockCodeNumber" />.
        /// </summary>
        /// <returns>The string with value example.</returns>
        public static string GetExampleValue()
        {
            return new BlockCodeNumber([-1, null, 123.123, -123.123, 0]).GetValue;
        }
    }
}

/// <summary>
///     The block code values extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeBitExtensions
{
    extension(BlockCodeBit)
    {
        /// <summary>
        ///     Gets the value example of <see cref="BlockCodeBit" />.
        /// </summary>
        /// <returns>The string with value example.</returns>
        public static string GetExampleValue()
        {
            return new BlockCodeBit(321, 0, null, 123).GetValue;
        }
    }
}

/// <summary>
///     The block code values extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeBoolExtensions
{
    extension(BlockCodeBoolean)
    {
        /// <summary>
        ///     Gets the value example of <see cref="BlockCodeBoolean" />.
        /// </summary>
        /// <returns>The string with value example.</returns>
        public static string GetExampleValue()
        {
            return new BlockCodeBoolean([true, false, null]).GetValue;
        }
    }
}

/// <summary>
///     The block code values extensions.
/// </summary>
[PublicAPI]
public static class BlockCodeBytesExtensions
{
    extension(BlockCodeBytes)
    {
        /// <summary>
        ///     Gets the value example of <see cref="BlockCodeBytes" />.
        /// </summary>
        /// <returns>The string with value example.</returns>
        public static string GetExampleValue()
        {
            return new BlockCodeBytes("EXAMPLE").GetValue;
        }
    }
}