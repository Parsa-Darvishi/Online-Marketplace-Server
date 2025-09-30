using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using System.Text.RegularExpressions;

namespace OnlineMarketplace.Application.Services;


public class CityService(
    IGenericRepository<City> cityRepository,
    IMapper mapper
    ) : ICityService
{
    /// <summary>
    /// سرویسی برای اضافه کردن شهر ها به سامانه.
    /// </summary>
    /// <param name="input">داده ی ورودی که از طریق لایه ی گراف کیو ال می‌آید.</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns></returns>
    /// <exception cref="DependedObjectsNotFound">زمانی که استان یافت نشود.</exception>
    public async Task AddAsync(CreateNewCityInput input, CancellationToken ct)
    {
        var dto = mapper.Map<CityDTO>(input);
        var entity = mapper.Map<City>(dto);
        await cityRepository.AddAsync(entity, ct);
        try
        {
            await cityRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DependedObjectsNotFound(nameof(CityDTO), nameof(ProvinceDTO));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("PrefixNumber"))
                indexName = "PrefixNumber";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(CityDTO), indexName);
        }
    }

    /// <summary>
    /// برای دریافت تمام شهر ها از سامانه
    /// </summary>
    /// <returns>یک آی کوئریبل دارای دی تی او ها.</returns>
    public IQueryable<CityDTO> GetAll()
        => cityRepository.GetAll<CityDTO>();

    /// <summary>
    /// بر اساس ایدی مد نظر، شهر مورد نظر را برمیگرداند.
    /// </summary>
    /// <param name="id">ایدی کاربر که داخل دیتابیس ذخیره شده است.</param>
    /// <returns>یک کوئریبل شامل شهر مورد نظر یا پوچ</returns>
    public IQueryable<CityDTO> GetById(int id)
        => cityRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<CityDTO>(mapper.ConfigurationProvider);

    /// <summary>
    /// آپدیت کردن متغیر های شهر
    /// </summary>
    /// <param name="input">داده ی ورودی از سمت گراف کیو ال</param>
    /// <param name="ct">برای کنسل کردن پردازش</param>
    /// <returns>ایدی شهر مورد نظر</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن شهر</exception>
    /// <exception cref="UniqueIndexValidationException">در صورت یکتا نبودن مقدار مورد نظر</exception>
    public async Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct)
    {
        var entity = await cityRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(CityDTO), input.Id);

        var dto = mapper.Map<CityDTO>(input);
        entity = mapper.Map<City>(dto);
        cityRepository.Update(entity);

        try
        {
            await cityRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DependedObjectsNotFound(nameof(CityDTO), nameof(ProvinceDTO));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("PrefixNumber"))
                indexName = "PrefixNumber";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(CityDTO), indexName);
        }

        return input.Id;
    }

    /// <summary>
    /// شهر مد نظر را پاک میکند
    /// </summary>
    /// <param name="id">آیدی ذخیره شده از شهر داخل دیتابیس</param>
    /// <param name="ct">برای کنسل کردن پردازش</param>
    /// <returns>ایدی شهر حذف شده</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن شهر با ایدی مد نظر</exception>
    /// <exception cref="RestrictedDeleteException"></exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var city = cityRepository.GetAll().Where(x => x.Id == id).FirstOrDefault();
        if (city is null)
            throw new NotFoundException(nameof(City), id);
        cityRepository.Delete(city);
        try
        {
            await cityRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(CityDTO), nameof(VendorDTO));
        }
        return id;
    }

}
