using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface ICityService
{
    /// <summary>
    /// سرویسی برای اضافه کردن شهر ها به سامانه.
    /// </summary>
    /// <param name="input">داده ی ورودی که از طریق لایه ی گراف کیو ال می‌آید.</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns></returns>
    /// <exception cref="DependedObjectsNotFound">زمانی که استان یافت نشود.</exception>
    Task AddAsync(CreateNewCityInput input, CancellationToken ct);

    /// <summary>
    /// برای دریافت تمام شهر ها از سامانه
    /// </summary>
    /// <returns>یک آی کوئریبل دارای دی تی او ها.</returns>
    [UseProjection]
    IQueryable<CityDTO> GetAll();

    /// <summary>
    /// بر اساس ایدی مد نظر، شهر مورد نظر را برمیگرداند.
    /// </summary>
    /// <param name="id">ایدی کاربر که داخل دیتابیس ذخیره شده است.</param>
    /// <returns>یک کوئریبل شامل شهر مورد نظر یا پوچ</returns>
    [UseProjection]
    IQueryable<CityDTO> GetById(int id);

    /// <summary>
    /// آپدیت کردن متغیر های شهر
    /// </summary>
    /// <param name="input">داده ی ورودی از سمت گراف کیو ال</param>
    /// <param name="ct">برای کنسل کردن پردازش</param>
    /// <returns>ایدی شهر مورد نظر</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن شهر</exception>
    Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct);

    /// <summary>
    /// شهر مد نظر را پاک میکند
    /// </summary>
    /// <param name="id">آیدی ذخیره شده از شهر داخل دیتابیس</param>
    /// <param name="ct">برای کنسل کردن پردازش</param>
    /// <returns>ایدی شهر حذف شده</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن شهر با ایدی مد نظر</exception>
    /// <exception cref="RestrictedDeleteException"></exception>
    Task<int> DeleteAsync(int id, CancellationToken ct);
}
