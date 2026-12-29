namespace SmartHome.BlockCode.Helpers;

internal static class ComparingExtensions
{
    public static bool NullableSequenceEqual<T>(this T?[]? first, T?[]? second)
    {
        if (first == null && second == null)
        {
            return true;
        }

        if (first == null || second == null)
        {
            return false;
        }

        if (first.Length != second.Length)
        {
            return false;
        }

        return !first.Where((t, i) =>
            !Equals(t, second[i]) || (t == null && second[i] != null) || (t != null && second[i] == null)).Any();
    }
}