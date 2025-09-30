using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ProvinceQueries
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProvinceDTO> GetAllProvinces(
        [Service] IProvinceService service)
        => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProvinceDTO> GetAllProvincesNoPage(
        [Service] IProvinceService service)
        => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProvinceDTO> GetProvinceById(
        int id,
        [Service] IProvinceService service)
        => service.GetById(id);
}
