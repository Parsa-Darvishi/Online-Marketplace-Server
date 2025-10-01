using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Interfaces;

public interface IProvinceService
{
    /// <summary>
    /// استان مورد نظر را ایجاد می‌نماید
    /// </summary>
    /// <param name="input">داده ای که لازم هست از لایه های بالاتر دریافت کند</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns></returns>
    /// <exception cref="UniqueIndexValidationException">در صورت وجود اسمی تکراری از استان داخل دیتابیس</exception>
    Task AddAsync(CreateNewProvinceInput input, CancellationToken ct);

    /// <summary>
    /// تمام استان هارا برمیگرداند.
    /// </summary>
    /// <returns>از جنس ای کوئریبل به دلیل پرفورمنس بهتر</returns>
    IQueryable<ProvinceDTO> GetAll();

    /// <summary>
    /// استان مربوط به ایدی مد نظر را برمیگرداند
    /// </summary>
    /// <param name="id">ایدی استان مد نظر</param>
    /// <returns>یک کوئریبل که یا شامل یک استان است یا خالی.</returns>
    IQueryable<ProvinceDTO> GetById(int id);

    /// <summary>
    /// استان مد نظر را تغییر میدهد.
    /// </summary>
    /// <param name="input">ورودی دریافتی از لایه های بالاتر</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns>ایدی استان تغییر یافته</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن استان با ایدی مد نظر</exception>
    /// <exception cref="UniqueIndexValidationException">در صورت تداخل نام جدید با نام هایی که داخل دیتابیس وجود دارد.</exception>
    Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct);

    /// <summary>
    /// استان مد نظر را پاک میکند
    /// </summary>
    /// <param name="id">ایدی استان مورد نظر</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns>ایدی استان پاک شده</returns>
    /// <exception cref="NotFoundException">در صورت عدم وجود استان داخل دیتابیس</exception>
    /// <exception cref="RestrictedDeleteException">در صورت وجود شهر زیرمجموعه</exception>
    Task<int> DeleteAsync(int id, CancellationToken ct);

}
