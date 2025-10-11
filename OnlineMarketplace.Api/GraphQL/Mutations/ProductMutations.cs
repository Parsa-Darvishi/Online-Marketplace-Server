using HotChocolate.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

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

    [Error<UniqueFieldValueError>]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [UseMutationConvention(
        InputArgumentName = "input",
        PayloadFieldName = "result")]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UploadProductImageAsync(
        int id,
        IFile file,
        [Service] IProductService productService,
        [Service] IImageStorageService imageStorage,
        CancellationToken ct)
    {

        try
        {
            var product = productService.GetById(id).FirstOrDefault();
            if (product is null)
            {
                throw new NotFoundException(nameof(Product), id);
            }
            await using var stream = file.OpenReadStream();
            product.ImageAdresses.Add(await imageStorage.SaveImageAsync(file.Name, stream, ct));
            var imageAdress = await imageStorage.SaveImageAsync(file.Name, stream, ct);
            await productService.AddImageAsync(imageAdress, id, ct);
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
