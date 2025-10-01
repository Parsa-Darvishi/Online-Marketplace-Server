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

public class ProvinceService(
    IGenericRepository<Province> provinceRepository,
    IMapper mapper) : IProvinceService
{



    /// <summary>
    /// استان مورد نظر را ایجاد می‌نماید
    /// </summary>
    /// <param name="input">داده ای که لازم هست از لایه های بالاتر دریافت کند</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns></returns>
    /// <exception cref="UniqueIndexValidationException">در صورت وجود اسمی تکراری از استان داخل دیتابیس</exception>
    public async Task AddAsync(CreateNewProvinceInput input, CancellationToken ct)
    {
        var dto = mapper.Map<ProvinceDTO>(input);
        var entity = mapper.Map<Province>(dto);
        await provinceRepository.AddAsync(entity, ct);
        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            Console.WriteLine(indexName);


            if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }
    }

    /// <summary>
    /// تمام استان هارا برمیگرداند.
    /// </summary>
    /// <returns>از جنس ای کوئریبل به دلیل پرفورمنس بهتر</returns>
    public IQueryable<ProvinceDTO> GetAll()
        => provinceRepository.GetAll<ProvinceDTO>();

    /// <summary>
    /// استان مربوط به ایدی مد نظر را برمیگرداند
    /// </summary>
    /// <param name="id">ایدی استان مد نظر</param>
    /// <returns>یک کوئریبل که یا شامل یک استان است یا خالی.</returns>
    public IQueryable<ProvinceDTO> GetById(int id)
        => provinceRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProvinceDTO>(mapper.ConfigurationProvider);

    /// <summary>
    /// استان مد نظر را تغییر میدهد.
    /// </summary>
    /// <param name="input">ورودی دریافتی از لایه های بالاتر</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns>ایدی استان تغییر یافته</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن استان با ایدی مد نظر</exception>
    /// <exception cref="UniqueIndexValidationException">در صورت تداخل نام جدید با نام هایی که داخل دیتابیس وجود دارد.</exception>
    public async Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct)
    {
        var entity = await provinceRepository.GetAll()
                    .Where(x => x.Id == input.Id)
                    .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(City), input.Id);

        var dto = mapper.Map<ProvinceDTO>(input);
        entity = mapper.Map<Province>(dto);
        provinceRepository.Update(entity);

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else if (indexName.Contains("PrefixNumber"))
                indexName = "PrefixNumber";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }

        return input.Id;
    }

    /// <summary>
    /// استان مد نظر را پاک میکند
    /// </summary>
    /// <param name="id">ایدی استان مورد نظر</param>
    /// <param name="ct">برای کنسل کردن پروسه</param>
    /// <returns>ایدی استان پاک شده</returns>
    /// <exception cref="NotFoundException">در صورت عدم وجود استان داخل دیتابیس</exception>
    /// <exception cref="RestrictedDeleteException">در صورت وجود شهر زیرمجموعه</exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var province = await provinceRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (province is null)
            throw new NotFoundException(nameof(City), id);
        provinceRepository.Delete(province);

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(ProvinceDTO), nameof(CityDTO));
        }

        return id;
    }
}
