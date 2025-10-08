using eShop.Catalog.Services.Errors;
using HotChocolate.Authorization;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Application.Services;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using System;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class ProductMutations
{
    [UseMutationConvention(
        InputTypeName = nameof(CreateNewProductInput),
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Error<ArgumentError>]
    [Error<UniqueFieldValueError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> CreateProduct(
        CreateNewProductInput input,
        [Service] IProductService service,
        CancellationToken ct)
    {
        try
        {
            await service.AddAsync(input, ct);
            return new ResultIdPayload(0);
        }
        catch (DependedObjectsNotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (InvalidStringTypeException ex)
        {
            return new(new ArgumentError(ex.Message));
        }
        catch (UniqueIndexValidationException ex)
        {
            return new(new UniqueFieldValueError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }

    [UseMutationConvention(
    InputTypeName = nameof(UpdateProvinceInput),
    PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Error<InvalidNameError>]
    [Error<UniqueFieldValueError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UpdateProduct(
        UpdateProductInput input,
        [Service] IProductService service,
        CancellationToken ct)
    {
        try
        {
            await service.UpdateAsync(input, ct);
            return new ResultIdPayload(input.Id);
        }
        catch (DependedObjectsNotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (InvalidStringTypeException ex)
        {
            return new(new ArgumentError(ex.Message));
        }
        catch (UniqueIndexValidationException ex)
        {
            return new(new UniqueFieldValueError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }


    [UseMutationConvention(PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Error<RestrictedChangeError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> DeleteProduct(
        int id,
        [Service] IProductService service,
        CancellationToken ct)
    {
        try
        {
            await service.DeleteAsync(id, ct);
            return new ResultIdPayload(id);
        }
        catch (NotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (RestrictedDeleteException ex)
        {
            return new(new RestrictedChangeError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }

    [Error<FileExtensionNotAllowedException>]
    [Error<NotFoundError>]
    [Error<UnknownError>]
    public static async Task<FieldResult<ResultIdPayload>> UploadProductImageAsync(
        [ID<Product>] int id,
        IFile file,
        [Service] IProductService productService,
        [Service] IImageStorageService imageStorage,
        CancellationToken ct)
    {

        try
        {
            var product = await productService.GetById(id).FirstOrDefaultAsync(ct);

            if (product is null)
            {
                throw new NotFoundException(nameof(Product), id);
            }

            await using var stream = file.OpenReadStream();
            product.ImageAdresses.Add(await imageStorage.SaveImageAsync(file.Name, stream, ct));
           // await productService.UpdateAsync(product, ct);
            return new ResultIdPayload(id);
        }
        catch (UniqueIndexValidationException ex)
        {
            return new(new UniqueFieldValueError(ex.Message));
        }
        catch (NotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }
}
