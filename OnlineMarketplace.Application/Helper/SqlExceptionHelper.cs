using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace OnlineMarketplace.Application.Helper
{
    public static class SqlExceptionHelper
    {
        public static string ParseUniqueIndexError(SqlException ex)
        {
            if (ex == null) return "ستون ناشناخته";

            var message = ex.Message ?? string.Empty;

            string? indexName = null;

            var patterns = new[]
            {
                @"with unique index '([^']+)'",
                @"UNIQUE KEY constraint '([^']+)'",
                @"constraint '([^']+)'",
                @"index '([^']+)'",
                @"\b(UQ__[A-Za-z0-9_]+)\b",
                @"\b(IX__[A-Za-z0-9_]+)\b",
                @"\b(UQ[A-Za-z0-9_]+)\b",
                @"\b(IX[A-Za-z0-9_]+)\b"
            };

            indexName = patterns
                .Select(p => Regex.Match(message, p, RegexOptions.IgnoreCase))
                .FirstOrDefault(m => m.Success && m.Groups.Count > 1)?
                .Groups[1].Value;

            if (string.IsNullOrWhiteSpace(indexName))
            {
                var alt = Regex.Match(message, @"'([^']+)'");
                if (alt.Success) indexName = alt.Groups[1].Value;
            }

            indexName ??= "ستون ناشناخته";

            var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Title", "عنوان" },
                { "Name", "نام" },
                { "Slug", "اسلاگ" },
                { "Description", "توضیحات" },
                { "PhoneNumber", "شماره تلفن" },
                { "NationalCode", "کد ملی" },
                { "PersonnelCode", "کد پرسنلی" },
                { "UnitName", "نام واحد" },
                { "VendorName", "نام فروشنده" },
                { "ColorName", "نام رنگ" },
                { "ColorCode", "کد رنگ"},
                { "IX_Colors_ColorCode", "کد رنگ" },
                { "PrefixNumber", "پیش شماره" },
                { "Email", "ایمیل" },
                { "Username", "نام کاربری" },
                { "Code", "کد" },
                { "Number", "شماره" },
                { "ProductTitle", "عنوان محصول" },
                { "ProductName", "نام محصول" },
                { "CategoryName", "نام دسته‌بندی" }
            };

            if (mapping.TryGetValue(indexName, out var field))
                return field;

            var parts = indexName.Split(new[] { "__", "_" }, System.StringSplitOptions.RemoveEmptyEntries);
            field = parts.Select(p => mapping.TryGetValue(p, out var f) ? f : null)
                         .FirstOrDefault(f => f != null);

            return field ?? "ستون ناشناخته";
        }

        public static string ParseForeignKeyError(SqlException ex)
        {
            if (ex == null) return "موجودیت ناشناخته";

            var message = ex.Message ?? string.Empty;

            var mapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Unit", "واحد" },
                { "Color", "رنگ" },
                { "Category", "دسته‌بندی" },
                { "Tag", "تگ" },
                { "Product", "محصول" },
                { "City", "شهر" },
                { "Province", "استان" }
            };

            var entity = mapping.Keys
                .Select(k => message.Contains(k, System.StringComparison.OrdinalIgnoreCase) ? mapping[k] : null)
                .FirstOrDefault(f => f != null);

            if (entity != null) return entity;

            var parts = Regex.Split(message, @"[_\s]+");
            entity = parts.Select(p => mapping.TryGetValue(p, out var e) ? e : null)
                          .FirstOrDefault(e => e != null);

            return entity ?? "موجودیت ناشناخته";
        }
    
}
}


/*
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
*/