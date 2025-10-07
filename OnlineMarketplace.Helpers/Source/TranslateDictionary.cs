namespace OnlineMarketplace.Helpers.Source;

public static class TranslateDictionary
{
    public static IReadOnlyDictionary<string, string> EntityNameTranslations { get; set; }
        = new Dictionary<string, string>()
        {
            { "CityDTO", "شهر" },
            { "ColorDTO", "رنگ" },
            { "LoginDTO", "ورود" },
            { "LoginResponse", "درخواست ورود" },
            { "ProvinceDTO", "استان" },
            { "TagDTO", "برچسب" },
            { "UnitDTO", "واحد" },
            { "UserDTO", "کاربر" },
            { "VendorDTO", "فروشنده" },
            { "ProductCategoryDTO", "دسته بندی محصول" },
            { "ProductDTO", "محصول" },
            { "ProductFeatureDTO", "ویژگی محصول" },

            { "City", "شهر" },
            { "Color", "رنگ" },
            { "ProductCategory", "دسته بندی محصول" },
            { "Province", "استان" },
            { "Role", "نقش" },
            { "Tag", "برچسب" },
            { "Unit", "واحد" },
            { "User", "کاربر" },
            { "Vendor", "فروشنده" },
            { "Product", "محصول" },
            { "ProductFeature", "ویژگی محصول" },

            {"ColorName", "نام رنگ" },
            {"ColorCode", "کد رنگ" },
            {"Email","ایمیل"},
            {"FirstName","نام"},
            {"LastName","نام خانوادگی"},
            {"Gender","جنسیت"},
            {"MobilePhone","شماره همراه"},
            {"NationalCode","کد ملی"},
            {"UserName","نام کاربری"},
            {"Password","رمز"},
            {"RoleName","نام نفش"},
            {"PhoneNumber","شماره تلفن"},
            {"Name", "نام" },
            {"Value", "مقدار" },
            {"Title", "عنوان" },
            {"Description", "توضیحات" },
            {"PrefixNumber", "پیش شماره" },
            {"Unknown", "ناشناخته" },
            {"UnknownIndex", "شاخص نا‌آشنا"},
            { "Slug", "اسلاگ" },
            { "UnitName", "نام واحد" },
        };
}
