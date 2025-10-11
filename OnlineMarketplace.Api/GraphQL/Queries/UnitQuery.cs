using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class UnitQuery
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<UnitDTO> GetAllUnits(
     [Service] IUnitService service)
     => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<UnitDTO> GetAllUnitsNoPage(
     [Service] IUnitService service)
 => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<UnitDTO> GetUnitById(
        int id,
        [Service] IUnitService service)
        => service.GetById(id);
}
