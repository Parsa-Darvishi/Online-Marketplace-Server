using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProductCategoryService
{
    /// <summary>
    /// برای اضافه کردن دسته بندی محصول به دیتابیس
    /// </summary>
    /// <param name="input">ورودی از لایه های بالاتر</param>
    /// <param name="ct">برای متوقف کردن پروسه</param>
    /// <returns></returns>
    /// <exception cref="InvalidNameException">زمانی که نام دریافت شده از ورودی، خالی یا پوچ باشد</exception>
    /// <exception cref="DependedObjectsNotFound">زمانی که طبقه ی پدر را از ورودی دریافت کند اما آنرا داخل دیتابیس پیدا نکند</exception>
    /// <exception cref="UniqueIndexValidationException">زمانی که اسلاگ یا نام وارد شده در دسته بندی خودش، تکراری باشد.</exception>
    Task AddAsync(CreateNewProductCategoryInput input, CancellationToken ct);

    /// <summary>
    /// تمام دسته بندی محصولات را برمیگرداند.
    /// </summary>
    /// <returns>تمام دسته بندی محصولات</returns>
    IQueryable<ProductCategoryDTO> GetAll();

    /// <summary>
    /// بر اساس ایدی طبقه بندی را برمیگرداند
    /// </summary>
    /// <param name="id">ایدی طبقه بندی</param>
    /// <returns>یک کوئریبل که یا خالی یا دارای مقدار مد نظر است.</returns>
    IQueryable<ProductCategoryDTO> GetById(int id);

    /// <summary>
    /// دسته بندی وارد شده را ویرایش میکند.
    /// </summary>
    /// <param name="input">ورودی از طرف لایه ی بالاتر</param>
    /// <param name="ct">برای متوقف کردن پروسه</param>
    /// <returns>ایدی طبقه بندی ویرایش شده</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن ورودی با ایدی مورد نظر در دیتابیس</exception>
    /// <exception cref="InvalidNameException">در صورت خالی یا پوچ بودن نام</exception>
    /// <exception cref="UniqueIndexValidationException">در صورت تکراری بودن نام یا اسلاگ در طبقه ی مد نظر داخل دیتابیس</exception>
    Task<int> UpdateAsync(UpdateProductCategoryInput input, CancellationToken ct);

    /// <summary>
    /// طبقه بندی محصول را حذف میکند
    /// </summary>
    /// <param name="id">ایدی طبقه ی محصول</param>
    /// <param name="ct">برای متوقف کردن پروسه</param>
    /// <returns>ایدی طبقه بندی حذف شده</returns>
    /// <exception cref="NotFoundException">در صورت پدا نشدن طبقه بندی مورد نظر</exception>
    /// <exception cref="RestrictedDeleteException">در صورت وجود طبقه بندی های دیگر داخل طبقه ی مورد نظر.</exception>
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
