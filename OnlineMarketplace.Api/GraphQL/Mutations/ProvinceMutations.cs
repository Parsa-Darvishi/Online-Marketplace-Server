using HotChocolate.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class ProvinceMutations
{
    [UseMutationConvention(
        InputTypeName = nameof(CreateNewProvinceInput),
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<UniqueFieldValueError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> CreateProvince(
        CreateNewProvinceInput input,
        [Service] IProvinceService service,
        CancellationToken ct)
    {
        try
        {
            await service.AddAsync(input, ct);
            return new ResultIdPayload(0);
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
    [Error<UniqueFieldValueError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UpdateProvince(
        UpdateProvinceInput input,
        [Service] IProvinceService service,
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
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Error<RestrictedChangeError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> DeleteProvince(
        int id,
        [Service] IProvinceService service,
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
}
