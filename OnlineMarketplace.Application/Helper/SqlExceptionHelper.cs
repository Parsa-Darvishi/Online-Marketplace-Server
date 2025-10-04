using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace OnlineMarketplace.Application.Helper;

public static class SqlExceptionHelper
{
    public static string ParseUniqueIndexError(SqlException ex)
    {
        if (ex == null) return "خطای ناشناخته دیتابیس";

        var message = ex.Message ?? string.Empty;

        var match = Regex.Match(message, @"(?:constraint|index)\s+'(.+?)'", RegexOptions.IgnoreCase);
        var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

        string fieldName;
        if (indexName.Contains("Name", StringComparison.OrdinalIgnoreCase))
            fieldName = "نام";
        else if (indexName.Contains("Slug", StringComparison.OrdinalIgnoreCase))
            fieldName = "اسلاگ";
        else if (indexName.Contains("PhoneNumber", StringComparison.OrdinalIgnoreCase))
            fieldName = "شماره تلفن";
        else if (indexName.Contains("NationalCode", StringComparison.OrdinalIgnoreCase))
            fieldName = "کد ملی";
        else if (indexName.Contains("PersonnelCode", StringComparison.OrdinalIgnoreCase))
            fieldName = "کد پرسنلی";
        else if (indexName.Contains("UnitName", StringComparison.OrdinalIgnoreCase))
            fieldName = "نام واحد";
        else if (indexName.Contains("VendorName", StringComparison.OrdinalIgnoreCase))
            fieldName = "نام فروشنده";
        else if (indexName.Contains("ColorName", StringComparison.OrdinalIgnoreCase))
            fieldName = "نام رنگ";
        else if (indexName.Contains("PrefixNumber", StringComparison.OrdinalIgnoreCase))
            fieldName = "پیش شماره";
        else
            fieldName = "ستون ناشناخته";

        return $"رکوردی با همین '{fieldName}' قبلا در دیتابیس ثبت شده،";
    }
}
