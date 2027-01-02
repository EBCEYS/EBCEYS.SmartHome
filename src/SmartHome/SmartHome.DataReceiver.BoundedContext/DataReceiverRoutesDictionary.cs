using JetBrains.Annotations;

namespace SmartHome.DataReceiver.BoundedContext;

/// <summary>
/// The data-receiver service routes' dictionary.
/// </summary>
[PublicAPI]
public static class DataReceiverRoutesDictionary
{
    /// <summary>
    /// THe service id.
    /// </summary>
    public const string ServiceId = "data-receiver";

    /// <summary>
    /// The base path.
    /// </summary>
    public const string BasePath = "/data-receiver";
}