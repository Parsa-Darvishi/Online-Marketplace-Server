using Microsoft.AspNetCore.Authorization;
using OnlineMarketplace.Api.GraphQL.Commons;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Helpers.Errors;
using System.Reflection.Metadata;

namespace OnlineMarketplace.Api.GraphQL.Mutations;

[MutationType]
public static class UnitMutation
{

    [UseMutationConvention(
        InputTypeName = nameof(CreateNewUnitInput),
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> CreateUnit(
        CreateNewUnitInput input,
        [Service] IUnitService service,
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
       InputTypeName = nameof(UpdateUnitInput),
        PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> UpdateUnit(
        UpdateUnitInput input,
        [Service]IUnitService service,
        CancellationToken ct)
    {
        try
        {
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
    InputTypeName = nameof(UpdateUnitInput),
    PayloadFieldName = "result")]
    [Error<UnknownError>]
    [Error<NotFoundError>]
    [Authorize]
    public static async Task<FieldResult<ResultIdPayload>> DeleteUnit(
    int id,
    [Service] IUnitService service,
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
