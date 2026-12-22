using System.Reflection;
using JetBrains.Annotations;

namespace SmartHome.BlockCode.Parsing.Parser;

/// <summary>
///     The block code validation result.
/// </summary>
/// <param name="SourceType">The source object type.</param>
/// <param name="Property">The property caused error.</param>
/// <param name="ErrorDescription">The error's description.</param>
/// <param name="Criticality">Indicates the validation's error criticality.</param>
[PublicAPI]
public sealed record BlockCodeValidationResult(
    Type SourceType,
    PropertyInfo? Property,
    string ErrorDescription,
    EBlockCodeValidationCrit Criticality);