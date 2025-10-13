using System.Runtime.CompilerServices;

namespace OnlineMarketplace.Helpers.Source;

public static class StringHelper
{
    public static string TrimAll(this string str)
    {
        str = str.Trim();
        str = str.Replace("  ", " ");
        return str;
    }
}
