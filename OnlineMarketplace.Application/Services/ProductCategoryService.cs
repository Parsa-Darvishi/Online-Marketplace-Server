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
using OnlineMarketplace.Helpers.Source;
using System.Text.RegularExpressions;

namespace OnlineMarketplace.Application.Services;

public class ProductCategoryService(
    IGenericRepository<ProductCategory> productCategoryRepository,
    IMapper mapper) : IProductCategoryService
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
    public async Task AddAsync(CreateNewProductCategoryInput input, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(input.Name))
            throw new InvalidNameException();

        var dto = mapper.Map<ProductCategoryDTO>(input);

        dto.Name = input.Name.Trim();
        dto.Slug = SlugHelper.GenerateSlug(name: input.Name);

        if (input.ParentId.HasValue)
        {
            var level = await productCategoryRepository.GetAll()
                .Where(x => x.Id == dto.ParentId)
                .Select(x => x.Level)
                .FirstOrDefaultAsync(ct);

            Console.WriteLine($"level is {level}");
            dto.Level = ++level;
        }
        else
        {
            dto.Level = 0;
        }

        var entity = mapper.Map<ProductCategory>(dto);

        await productCategoryRepository.AddAsync(entity, ct);
        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            throw new DependedObjectsNotFound(nameof(ProductCategory), nameof(ProductCategory));
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Slug"))
                indexName = "Slug";
            else if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProductCategory), indexName);
        }
    }

    /// <summary>
    /// تمام دسته بندی محصولات را برمیگرداند.
    /// </summary>
    /// <returns>تمام دسته بندی محصولات</returns>
    public IQueryable<ProductCategoryDTO> GetAll()
        => productCategoryRepository.GetAll<ProductCategoryDTO>();

    /// <summary>
    /// بر اساس ایدی طبقه بندی را برمیگرداند
    /// </summary>
    /// <param name="id">ایدی طبقه بندی</param>
    /// <returns>یک کوئریبل که یا خالی یا دارای مقدار مد نظر است.</returns>
    public IQueryable<ProductCategoryDTO> GetById(int id)
        => productCategoryRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProductCategoryDTO>(mapper.ConfigurationProvider);

    /// <summary>
    /// دسته بندی وارد شده را ویرایش میکند.
    /// </summary>
    /// <param name="input">ورودی از طرف لایه ی بالاتر</param>
    /// <param name="ct">برای متوقف کردن پروسه</param>
    /// <returns>ایدی طبقه بندی ویرایش شده</returns>
    /// <exception cref="NotFoundException">در صورت پیدا نشدن ورودی با ایدی مورد نظر در دیتابیس</exception>
    /// <exception cref="InvalidNameException">در صورت خالی یا پوچ بودن نام</exception>
    /// <exception cref="UniqueIndexValidationException">در صورت تکراری بودن نام یا اسلاگ در طبقه ی مد نظر داخل دیتابیس</exception>
    public async Task<int> UpdateAsync(UpdateProductCategoryInput input, CancellationToken ct)
    {
        if (!await productCategoryRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .AnyAsync(ct))
            throw new NotFoundException(nameof(ProductCategory), input.Id);

        if (string.IsNullOrWhiteSpace(input.Name))
            throw new InvalidNameException();
        input.Name = input.Name.Trim();

        var dto = mapper.Map<ProductCategoryDTO>(input);
        dto.Slug = SlugHelper.GenerateSlug(dto.Name);

        if (input.ParentId.HasValue)
        {
            var level = await productCategoryRepository.GetAll()
                .Where(x => x.Id == dto.ParentId)
                .Select(x => x.Level)
                .FirstOrDefaultAsync(ct);

            dto.Level = ++level;
        }
        else
        {
            dto.Level = 0;
        }
        Console.WriteLine(dto.Level);
        var entity = mapper.Map<ProductCategory>(dto);
        productCategoryRepository.Update(entity);

        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else if (indexName.Contains("Slug"))
                indexName = "Slug";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProductCategory), indexName);
        }
        return input.Id;
    }

    /// <summary>
    /// طبقه بندی محصول را حذف میکند
    /// </summary>
    /// <param name="id">ایدی طبقه ی محصول</param>
    /// <param name="ct">برای متوقف کردن پروسه</param>
    /// <returns>ایدی طبقه بندی حذف شده</returns>
    /// <exception cref="NotFoundException">در صورت پدا نشدن طبقه بندی مورد نظر</exception>
    /// <exception cref="RestrictedDeleteException">در صورت وجود طبقه بندی های دیگر داخل طبقه ی مورد نظر.</exception>
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var productCategory = await productCategoryRepository.GetAll()
            .Where(x => x.Id == id).FirstOrDefaultAsync(ct);
        if (productCategory is null)
            throw new NotFoundException(nameof(ProductCategory), id);
        productCategoryRepository.Delete(productCategory);
        try
        {
            await productCategoryRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(ProductCategory), nameof(ProductCategory));
        }
        return id;
    }
}
