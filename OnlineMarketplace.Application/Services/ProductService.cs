using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;

public class ProductService : IProductService
{

    private readonly List<Product> _products = new()
{
    new Product { CategoryId = 1, BrandId = 1, Name = "Laptop", NameFa = "لپ‌تاپ", Description = "High performance laptop", IsReturnable = true, CreatedAt = DateTime.Now.AddDays(-10), UpdatedAt = DateTime.Now.AddDays(-1) },
    new Product { CategoryId = 2, BrandId = 2, Name = "Shirt", NameFa = "پیراهن", Description = "Cotton shirt", IsReturnable = false, CreatedAt = DateTime.Now.AddDays(-5), UpdatedAt = DateTime.Now },
    new Product { CategoryId = 1, BrandId = 3, Name = "Smartphone", NameFa = "گوشی هوشمند", Description = "Latest model smartphone", IsReturnable = true, CreatedAt = DateTime.Now.AddDays(-8), UpdatedAt = DateTime.Now.AddDays(-2) },
    new Product { CategoryId = 3, BrandId = 4, Name = "Refrigerator", NameFa = "یخچال", Description = "Double door refrigerator", IsReturnable = true, CreatedAt = DateTime.Now.AddDays(-15), UpdatedAt = DateTime.Now.AddDays(-1) }
};

    public Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var dto = new ProductDTO
        {
            CategoryId = input.CategoryId,
            BrandId = input.BrandId,
            Name = input.Name,
            NameFa = input.NameFa,
            Description = input.Description,
            IsReturnable = input.IsReturnable,
            Createt = input.Createt,
            UpdateAt = input.UpdateAt
        };

        var entity = new Product
        {
            CategoryId = dto.CategoryId,
            BrandId = dto.BrandId,
            Name = dto.Name,
            NameFa = dto.NameFa,
            Description = dto.Description,
            IsReturnable = dto.IsReturnable,
            CreatedAt = dto.Createt,
            UpdatedAt = dto.UpdateAt
        };

        _products.Add(entity);

        return Task.CompletedTask;
    }

    public Task<int> AddImageAsync(string ImageAdress, int id, CancellationToken ct)
    {
        return Task.FromResult(1);
    }

    public Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null) throw new DeleteConflictException(nameof(product),id);

        _products.Remove(product);
        return Task.FromResult(1);
    }

    public IQueryable<ProductDTO> GetAll()
    {
        var dtos = _products.Select(p => new ProductDTO
        {
            Id = p.Id,
            CategoryId = p.CategoryId,
            BrandId = p.BrandId,
            Name = p.Name,
            NameFa = p.NameFa,
            Description = p.Description,
            IsReturnable = p.IsReturnable,
            Createt = p.CreatedAt,
            UpdateAt = p.UpdatedAt
        });

        return dtos.AsQueryable();
    }

    public IQueryable<ProductDTO> GetById(int id)
    {
        var dtos = _products
                 .Where(p => p.Id == id)
                 .Select(p => new ProductDTO
                 {
                     CategoryId = p.CategoryId,
                     BrandId = p.BrandId,
                     Name = p.Name,
                     NameFa = p.NameFa,
                     Description = p.Description,
                     IsReturnable = p.IsReturnable,
                     Createt = p.CreatedAt,
                     UpdateAt = p.UpdatedAt
                 });

        return dtos.AsQueryable();
    }

    public Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));

        var entity = _products.FirstOrDefault(p=> p.BrandId == input.BrandId);
        if (entity == null) return Task.FromResult(0);
        
        var dto = new ProductDTO
        {
            CategoryId = input.CategoryId,
            BrandId = input.BrandId,
            Name = input.Name,
            NameFa = input.NameFa,
            Description = input.Description,
            IsReturnable = input.IsReturnable,
            Createt = input.Createt,
            UpdateAt = input.UpdateAt
        };

        entity.CategoryId = dto.CategoryId;
        entity.BrandId = dto.BrandId;
        entity.Name = dto.Name;
        entity.NameFa = dto.NameFa;
        entity.Description = dto.Description;
        entity.IsReturnable = dto.IsReturnable;
        entity.CreatedAt = dto.Createt;
        entity.UpdatedAt = dto.UpdateAt;

        return Task.FromResult(1);
    }
}


#region [Before_ProductService]
/*
public class ProductService(
    IMapper mapper,
    IGenericRepository<Product> productRepository,
    IGenericRepository<Tag> tagRepository,
    IGenericRepository<Feature> featureRepository,
    IImageStorageService imageService) : IProductService
{
    //public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    //{
    //    if (string.IsNullOrWhiteSpace(input.Title))
    //        throw new InvalidStringTypeException(input.Title);
    //    if (string.IsNullOrWhiteSpace(input.Description))
    //        throw new InvalidStringTypeException(input.Title);

    //    if (input.ImageAddresses.Count < 1)
    //        throw new Exception();

    //    var dto = mapper.Map<ProductDTO>(input);   

    //    dto.Slug = SlugHelper.GenerateSlug(name: dto.Title);


    //    if (imageService.GetFilePath(input.ThumbnailAddress) is null)
    //        throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ThumbnailAddress));

    //    foreach (var image in input.ImageAddresses)
    //    {
    //        if (imageService.GetFilePath(image) is null)
    //            throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ImageAddresses));
    //    }

    //    var entity = mapper.Map<Product>(dto);

    //    var tags = await tagRepository.GetAll()
    //        .AsTracking()
    //        .Where(x => input.TagIds.Contains(x.Id))
    //        .ToListAsync(ct);


    //    entity.Tags = tags;

    //    if (entity.Tags.Count < input.TagIds.Count)
    //        throw new DependedObjectsNotFoundException(nameof(Product), nameof(Tag));

    //    await productRepository.AddAsync(entity, ct);


    //    try
    //    {
    //        await productRepository.SaveChangesAsync(ct);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);
    //        var dependedObject = "Unknown";
    //        if (sqlEx.Message.Contains("Unit"))
    //            dependedObject = "Unit";
    //        else if (sqlEx.Message.Contains("Color"))
    //            dependedObject = "Color";
    //        else if (sqlEx.Message.Contains("Category"))
    //            dependedObject = "ProductCategory";
    //        throw new DependedObjectsNotFoundException(nameof(Product), dependedObject);

    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
    //    (sqlEx.Number == 2601 || sqlEx.Number == 2627))
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);

    //        var message = sqlEx.Message;
    //        var match = Regex.Match(message, @"with unique index '(.+?)'");

    //        var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

    //        if (indexName.Contains("Title"))
    //            indexName = "Title";
    //        else if (indexName.Contains("Description"))
    //            indexName = "Description";
    //        else if (indexName.Contains("Slug"))
    //            indexName = "Slug";
    //        else
    //            indexName = "Unknown";

    //        throw new UniqueIndexValidationException(nameof(CityDTO), indexName);
    //    }
    //    catch
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);
    //        throw;
    //    }
    //}



    //public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    //{
    //    if (string.IsNullOrEmpty(input.Title))
    //        throw new InvalidStringTypeException(input.Title);
    //    if (string.IsNullOrEmpty(input.Description))
    //        throw new InvalidStringTypeException(input.Description);

    //    if (input.ImageAddresses == null || input.ImageAddresses.Count < 1)
    //        throw new InvalidOperationException("حداقل یک آدرس عکس مورد نیاز هست");

    //    var dto = mapper.Map<ProductDTO>(input);
    //    dto.Slug = SlugHelper.GenerateSlug(name: dto.Slug);

    //    if (imageService.GetFilePath(input.ThumbnailAddress) is null)
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(dto.ThumbnailAddress));

    //    foreach (var image in input.ImageAddresses)
    //    {
    //        if (imageService.GetFilePath(image) is null)
    //            throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(dto.ThumbnailAddress));
    //    }

    //    var entity = mapper.Map<Product>(dto);

    //    var tags = await tagRepository.GetAll().AsTracking()
    //            .Where(x => input.TagIds.Contains(x.Id))
    //            .ToListAsync(ct);

    //    entity.Tags = tags;

    //    if (entity.Tags.Count < input.TagIds.Count)
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(TagDTO));

    //    await productRepository.AddAsync(entity, ct);
    //    try
    //    {
    //        await productRepository.SaveChangesAsync(ct);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);

    //        var dependedObjectTranslated = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), dependedObjectTranslated);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
    //           (sqlEx.Number == 2601 || sqlEx.Number == 2627))
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);

    //        var fieldNameTranslated = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

    //        throw new UniqueIndexValidationException(nameof(ProductDTO), fieldNameTranslated);
    //    }
    //    catch
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);
    //        throw;
    //    }
    //}

    //public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    //{
    //    if (string.IsNullOrEmpty(input.Title))
    //        throw new InvalidStringTypeException(input.Title);
    //    if (string.IsNullOrEmpty(input.Description))
    //        throw new InvalidStringTypeException(input.Description);

    //    if (input.ImageAddresses == null || input.ImageAddresses.Count < 1)
    //        throw new InvalidOperationException("حداقل یک آدرس عکس مورد نیاز هست");

    //    if (input.ProductFeatures == null)
    //        input.ProductFeatures = new List<ProductFeatureInput>();

    //    //if (input.ProductFeatures
    //    //         .Select(x => x.FeatureId)
    //    //         .GroupBy(id => id)
    //    //         .Any(g => g.Count() > 1))
    //    //{
    //    //    throw new UniqueIndexValidationException(nameof(ProductDTO), nameof(ProductFeatureDTO));
    //    //}

    //    var featureIds = new HashSet<int>();

    //    foreach (var feature in input.ProductFeatures)
    //    {
    //        if (!featureIds.Add(feature.FeatureId))
    //        {
    //            throw new UniqueIndexValidationException(nameof(ProductDTO), nameof(ProductFeatureDTO));
    //        }
    //    }

    //    if (imageService.GetFilePath(input.ThumbnailAddress) is null)
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(input.ThumbnailAddress));

    //    foreach (var image in input.ImageAddresses)
    //    {
    //        if (imageService.GetFilePath(image) is null)
    //            throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(image));
    //    }

    //    var dto = mapper.Map<ProductDTO>(input);

    //    dto.Slug = SlugHelper.GenerateSlug(name: string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);

    //    var entity = mapper.Map<Product>(dto);

    //    var tags = await tagRepository.GetAll().AsTracking()
    //            .Where(x => input.TagIds.Contains(x.Id))
    //            .ToListAsync(ct);

    //    entity.Tags = tags;

    //    if (entity.Tags.Count < (input.TagIds?.Count ?? 0))
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(TagDTO));

    //    if (input.ProductFeatures.Any())
    //    {
    //        var featureIds = input.ProductFeatures.Select(pf => pf.FeatureId).ToList();

    //        var featuresFromDb = await featureRepository.GetAll().AsTracking()
    //            .Where(f => featureIds.Contains(f.Id))
    //            .ToListAsync(ct);

    //        if (featuresFromDb.Count < featureIds.Count)
    //        {
    //            var foundIds = featuresFromDb.Select(f => f.Id).ToHashSet();
    //            var missing = featureIds.Where(id => !foundIds.Contains(id)).ToList();
    //            throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(Feature));
    //        }

    //        foreach (var pfInput in input.ProductFeatures)
    //        {
    //            if (string.IsNullOrEmpty(pfInput.Value))
    //            {
    //                throw new InvalidStringTypeException(nameof(pfInput.Value));
    //            }

    //            var pfEntity = new ProductFeature
    //            {
    //                FeatureId = pfInput.FeatureId,
    //                Value = pfInput.Value
    //            };

    //            entity.ProductFeatures.Add(pfEntity);
    //        }
    //    }

    //    await productRepository.AddAsync(entity, ct);

    //    try
    //    {
    //        await productRepository.SaveChangesAsync(ct);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
    //    {
    //        // foreign key violation -> likely depended object missing, cleanup image
    //        imageService.DeleteImage(dto.ThumbnailAddress);

    //        var dependedObjectTranslated = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
    //        throw new DependedObjectsNotFoundException(nameof(ProductDTO), dependedObjectTranslated);
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
    //           (sqlEx.Number == 2601 || sqlEx.Number == 2627))
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);

    //        var fieldNameTranslated = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);

    //        throw new UniqueIndexValidationException(nameof(ProductDTO), fieldNameTranslated);
    //    }
    //    catch
    //    {
    //        imageService.DeleteImage(dto.ThumbnailAddress);
    //        throw;
    //    }
    //}

    public async Task AddAsync(CreateNewProductInput input, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(input.Title))
            throw new InvalidStringTypeException(input.Title);

        if (string.IsNullOrEmpty(input.Description))
            throw new InvalidStringTypeException(input.Description);

        if (input.ImageAddresses == null || input.ImageAddresses.Count < 1)
            throw new RequiredCollectionEmptyException(nameof(ProductDTO), nameof(input.ImageAddresses));

        input.Title = input.Title.TrimAll();

        input.ProductFeatures ??= new List<ProductFeatureInput>();
        input.TagIds ??= new List<int>();

        var seenSameFeatureIds = new HashSet<int>();
        foreach (var feature in input.ProductFeatures)
        {
            if (!seenSameFeatureIds.Add(feature.FeatureId))
                throw new UniqueIndexValidationException(nameof(ProductDTO), nameof(ProductFeatureDTO));
        }

        if (imageService.GetFilePath(input.ThumbnailAddress) is null)
            throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(input.ThumbnailAddress));

        foreach (var image in input.ImageAddresses)
        {
            if (imageService.GetFilePath(image) is null)
                throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(image));
        }

        List<Tag> tags = new();
        if (input.TagIds.Any())
        {
            tags = await tagRepository.GetAll().AsTracking()
                .Where(x => input.TagIds.Contains(x.Id))
                .ToListAsync(ct);

            if (tags.Count < input.TagIds.Count)
            {
                throw new DependedObjectCountMismatchException(
                    nameof(ProductDTO),
                    nameof(TagDTO),
                    input.TagIds.Count,
                    tags.Count
                );
            }
        }

        if (input.ProductFeatures.Any())
        {
            var featureIdList = input.ProductFeatures.Select(pf => pf.FeatureId).ToList();
            var featuresFromDb = await featureRepository.GetAll().AsTracking()
                .Where(f => featureIdList.Contains(f.Id))
                .ToListAsync(ct);

            if (featuresFromDb.Count < featureIdList.Count)
            {
                var foundIds = featuresFromDb.Select(f => f.Id).ToHashSet();
                var missing = featureIdList.Where(id => !foundIds.Contains(id)).ToList();

                throw new DependedObjectCountMismatchException(
                    nameof(FeatureDTO), 
                    nameof(ProductDTO),
                    featureIdList.Count,
                    featuresFromDb.Count
                );
            }
        }

        var dto = mapper.Map<ProductDTO>(input);

        dto.Slug = SlugHelper.GenerateSlug(name: string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);

        var entity = mapper.Map<Product>(dto);

        entity.Tags = tags;

        if (input.ProductFeatures.Any())
        {
            foreach (var pfInput in input.ProductFeatures)
            {
                if (string.IsNullOrEmpty(pfInput.Value))
                    throw new InvalidStringTypeException(nameof(pfInput.Value));

                var pfEntity = new ProductFeature
                {
                    FeatureId = pfInput.FeatureId,
                    Value = pfInput.Value
                };

                entity.ProductFeatures.Add(pfEntity);
            }
        }

        await productRepository.AddAsync(entity, ct);

        try
        {
            await productRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && sqlEx.Number == 547)
        {
            imageService.DeleteImage(dto.ThumbnailAddress);

            var dependedObjectTranslated = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
            throw new DependedObjectsNotFoundException(nameof(ProductDTO), dependedObjectTranslated);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
               (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            imageService.DeleteImage(dto.ThumbnailAddress);

            var fieldNameTranslated = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
            throw new UniqueIndexValidationException(nameof(ProductDTO), fieldNameTranslated);
        }
        catch
        {
            imageService.DeleteImage(dto.ThumbnailAddress);
            throw;
        }
    }

    public IQueryable<ProductDTO> GetAll()
    => productRepository.GetAll().ProjectTo<ProductDTO>(mapper.ConfigurationProvider);

    public IQueryable<ProductDTO> GetById(int id)
        => productRepository.GetAll().Where(x => x.Id == id)
        .ProjectTo<ProductDTO>(mapper.ConfigurationProvider);

    //public async Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct)
    //{
    //    if (string.IsNullOrWhiteSpace(input.Title))
    //        throw new InvalidStringTypeException(nameof(input.Title));
    //    if (string.IsNullOrWhiteSpace(input.Description))
    //        throw new InvalidStringTypeException(nameof(input.Description));

    //    if (input.ImageAddresses.Count < 1)
    //        throw new Exception();

    //    if (!await productRepository.GetAll()
    //        .Where(x => x.Id == input.Id).AnyAsync(ct))
    //        throw new NotFoundException(nameof(Product), input.Id);

    //    var tagEntities = await tagRepository.GetAll()
    //        .AsTracking()
    //        .Where(t => input.TagIds.Contains(t.Id))
    //        .ToListAsync(ct);

    //    var missingTagIds = input.TagIds.Except(tagEntities.Select(t => t.Id)).ToList();
    //    if (missingTagIds.Any())
    //        throw new DependedObjectsNotFoundException(nameof(Tag), $"تگ ها پیدا نشدند: {string.Join(",", missingTagIds)}");

    //    var dto = mapper.Map<ProductDTO>(input);

    //    if (imageService.GetFilePath(input.ThumbnailAddress) is null)
    //        throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ThumbnailAddress));

    //    foreach (var image in input.ImageAddresses)
    //    {
    //        if (imageService.GetFilePath(image) is null)
    //            throw new DependedObjectsNotFoundException(nameof(Product), nameof(dto.ImageAddresses));
    //    }

    //    var product = mapper.Map<Product>(dto);

    //    product.Tags = tagEntities;

    //    product.Slug = SlugHelper.GenerateSlug(product.Title);

    //    productRepository.Update(product);

    //    try
    //    {
    //        await productRepository.SaveChangesAsync(ct);
    //        return product.Id;
    //    }
    //    catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx)
    //    {
    //        // FK violation
    //        if (sqlEx.Number == 547)
    //        {
    //            var dependedObject = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
    //            throw new DependedObjectsNotFoundException(nameof(Product), dependedObject);
    //        }

    //        // Unique index violation
    //        if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
    //        {
    //            var fieldName = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
    //            throw new UniqueIndexValidationException(nameof(Product), fieldName);
    //        }

    //        throw;
    //    }

    //}

    public async Task<int> UpdateAsync(UpdateProductInput input, CancellationToken ct)
    {
        if (input == null) throw new ArgumentNullException(nameof(input));
        if (string.IsNullOrWhiteSpace(input.Title))
            throw new InvalidStringTypeException(nameof(input.Title));
        if (string.IsNullOrWhiteSpace(input.Description))
            throw new InvalidStringTypeException(nameof(input.Description));
        if (input.ImageAddresses == null || input.ImageAddresses.Count < 1)
            throw new RequiredCollectionEmptyException(nameof(ProductDTO), nameof(input.ImageAddresses));

        input.Title = input.Title.TrimAll();

        input.ProductFeatures ??= new List<ProductFeatureInput>();
        input.TagIds ??= new List<int>();

        var existingProduct = await productRepository.GetAll()
            .AsTracking()
            .Include(p => p.Tags)
            .Include(p => p.ProductFeatures)
            .FirstOrDefaultAsync(p => p.Id == input.Id, ct);

        if (existingProduct == null)
            throw new NotFoundException(nameof(Product), input.Id);

        var seenFeatureIds = new HashSet<int>();
        foreach (var pf in input.ProductFeatures)
        {
            if (!seenFeatureIds.Add(pf.FeatureId))
                throw new UniqueIndexValidationException(nameof(ProductDTO), nameof(ProductFeatureDTO));
        }

        if (imageService.GetFilePath(input.ThumbnailAddress) is null)
            throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(input.ThumbnailAddress));

        foreach (var image in input.ImageAddresses)
        {
            if (imageService.GetFilePath(image) is null)
                throw new DependedObjectsNotFoundException(nameof(ProductDTO), nameof(image));
        }

        List<Tag> tagEntities = new();
        if (input.TagIds.Any())
        {
            tagEntities = await tagRepository.GetAll().AsTracking()
                .Where(t => input.TagIds.Contains(t.Id))
                .ToListAsync(ct);

            if (tagEntities.Count < input.TagIds.Count)
            {
                throw new DependedObjectCountMismatchException(
                    nameof(ProductDTO),
                    nameof(TagDTO),
                    input.TagIds.Count,
                    tagEntities.Count
                );
            }
        }

        if (input.ProductFeatures.Any())
        {
            var featureIdList = input.ProductFeatures.Select(pf => pf.FeatureId).ToList();
            var featuresFromDb = await featureRepository.GetAll().AsTracking()
                .Where(f => featureIdList.Contains(f.Id))
                .ToListAsync(ct);

            if (featuresFromDb.Count < featureIdList.Count)
            {
                throw new DependedObjectCountMismatchException(
                    nameof(FeatureDTO),
                    nameof(ProductDTO),
                    featureIdList.Count,
                    featuresFromDb.Count
                );
            }
        }

        var dto = mapper.Map<ProductDTO>(input);

        if (string.IsNullOrWhiteSpace(dto.Title))
            dto.Title = input.Title;

        dto.Slug = SlugHelper.GenerateSlug(name: string.IsNullOrWhiteSpace(dto.Slug) ? dto.Title : dto.Slug);

        mapper.Map(dto, existingProduct);

        existingProduct.Title = input.Title;
        existingProduct.Description = input.Description;
        existingProduct.ThumbnailAddress = input.ThumbnailAddress;
        existingProduct.ImageAddresses = input.ImageAddresses;

        existingProduct.Slug = dto.Slug;

        existingProduct.Tags.Clear();
        foreach (var tag in tagEntities)
            existingProduct.Tags.Add(tag);

        existingProduct.ProductFeatures.Clear();
        foreach (var pfInput in input.ProductFeatures)
        {
            if (string.IsNullOrWhiteSpace(pfInput.Value))
                throw new InvalidStringTypeException(nameof(pfInput.Value));

            existingProduct.ProductFeatures.Add(new ProductFeature
            {
                FeatureId = pfInput.FeatureId,
                Value = pfInput.Value
            });
        }

        productRepository.Update(existingProduct);

        try
        {
            await productRepository.SaveChangesAsync(ct);
            return existingProduct.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx)
        {
            if (sqlEx.Number == 547)
            {
                var dependedObject = SqlExceptionHelper.ParseForeignKeyError(sqlEx);
                throw new DependedObjectsNotFoundException(nameof(ProductDTO), dependedObject);
            }

            if (sqlEx.Number == 2601 || sqlEx.Number == 2627)
            {
                var fieldName = SqlExceptionHelper.ParseUniqueIndexError(sqlEx);
                throw new UniqueIndexValidationException(nameof(ProductDTO), fieldName);
            }
            throw;
        }
    }

    public async Task<int> AddImageAsync(string ImageAdress, int id, CancellationToken ct)
    {
        var product = await productRepository.GetAll()
            .Where(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        product.ImageAddresses.Add(ImageAdress);
        productRepository.Update(product);
        await productRepository.SaveChangesAsync(ct);
        return id;
    }

    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var product = await productRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);


        if (product is null)
            throw new NotFoundException(nameof(City), id);

        foreach (var address in product.ImageAddresses)
        {
            imageService.DeleteImage(address);
        }

        imageService.DeleteImage(product.ThumbnailAddress);

        productRepository.Delete(product);

        try
        {
            await productRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            var dependedObject = "Unknown";
            if (sqlEx.Message.Contains("Tag"))
                dependedObject = "Tag";
            else if (sqlEx.Message.Contains("Feature"))
                dependedObject = nameof(ProductFeature);

            throw new RestrictedDeleteException(nameof(Product), dependedObject);
        }

        return id;
    }
}

*/
#endregion