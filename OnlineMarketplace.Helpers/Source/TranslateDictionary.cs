namespace OnlineMarketplace.Helpers.Source;

public static class TranslateDictionary
{
    public static IReadOnlyDictionary<string, string> EntityNameTranslations { get; set; }
        = new Dictionary<string, string>()
        {
        #region [Translate English To Persian]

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
            { "Id", "آیدی یا شناسه یکتا" },
            {"Feature", "ویژگی" },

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
            {"UnknownIndex", "شاخص یا ایندکس نا‌آشنا"},
            { "Slug", "اسلاگ" },
            { "UnitName", "نام واحد" },
            {"ThumbnailAddress", "تصویر اصلی" },
            {"image", "عکس" },
            {"Image", "عکس" },

            {"InvalidStringType", "این موجودیت '{0}' نمی‌تواند خالی یا نال باشد."},
            {"DeleteConflict", "این موجودیت '{0}' با این شناسه '{1}' نمی‌تواند حذف شود."},
            {"NotFound","برای این موجودیت '{0}' شناسه یکتا با این عدد '{1}' پیدا نشد." },
            {"UniqueIndexValidation", "مقدار این '{0}' برای '{1}' باید یکتا باشد." },
            {"RestrictedDelete", "برای حذف '{0}' ابتدا باید '{1}' حذف شود." },
            {"DependedObjectNotFound", "'{0}' به دلیل وابستگی به '{1}' پیدا نشد" },
            {"UniqueIndex", "برای '{0}' مقدار '{1}' باید یکتا باشد." },
            {"DependedObjectCountMismatch", "تعداد '{0}' که برای '{1}' فرستاده شده ({2}) عدد می باشد. که با تعداد موجود در پایگاه داده ({3}) مطابقت ندارد. ابتدا موارد لازم را اضافه کنید."},
            { "RequiredCollectionEmpty", "موجودیت '{0}' باید حداقل یک مورد یا یک آرایه خالی در '{1}' داشته باشد." },
            { "InvalidEnumValue", "مقدار '{1}' برای نوع شمارشی یا Enum '{0}' معتبر نیست." }

#endregion
        };
}
