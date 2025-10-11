using HotChocolate.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class FeatureMutations
{
    [UseMutationConvention(
  InputTypeName = nameof(CreateNewFeatureInput),
  PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> CreateFeature(
        CreateNewFeatureInput input,
        [Service] IFeatureService service,
        CancellationToken ct)
    {
        try
        {
            await service.AddAsync(input, ct);
            return new FieldResult<ResultIdPayload>(new ResultIdPayload(0));
        }
        catch (DependedObjectsNotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
        }
        catch (Exception ex)
        {
            return new(new UnknownError(ex.Message));
        }
    }

    [UseMutationConvention(
        InputTypeName =nameof(UpdateFeatureInput),
        PayloadFieldName ="result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UpdateFeature(
        UpdateFeatureInput input,
        [Service] IFeatureService service,
        CancellationToken ct)
    {
        try
        {
            await service.UpdateAsync(input,ct);
            return new FieldResult<ResultIdPayload>(new ResultIdPayload(0));
        }
        catch (DependedObjectsNotFoundException ex)
        {
            return new(new NotFoundError(ex.Message));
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
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> DeleteFeature(
       int id,
       [Service] IFeatureService service,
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
