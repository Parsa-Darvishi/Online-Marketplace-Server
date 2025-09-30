using HotChocolate.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class ColorMutation
{
    [UseMutationConvention(
      InputTypeName = nameof(CreateNewColorInput),
      PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> CreateColor(
      CreateNewColorInput input,
      [Service] IColorService service,
      CancellationToken ct)
    {
        try
        {
            await service.AddAsync(input, ct);
            return new ResultIdPayload(0);
        }
        catch (DependedObjectsNotFound ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }
    [UseMutationConvention(
    InputTypeName = nameof(UpdateColorInput),
    PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UpdateColor(
        UpdateColorInput input,
        [Service] IColorService service,
        CancellationToken ct)
    {
        try
        {
            await service.UpdateAsync(input, ct);
            await service.UpdateAsync(input, ct);
            return new ResultIdPayload(input.Id);
        }
        catch (DependedObjectsNotFound ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }


    [UseMutationConvention(
        InputTypeName = nameof(UpdateColorInput),
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> DeleteColor(
        int id,
        [Service] IColorService service,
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
