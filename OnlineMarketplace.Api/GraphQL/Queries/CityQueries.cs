using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class CityQueries
{
    [Authorize]
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<CityDTO> GetAllCities(
        [Service] ICityService service)
        => service.GetAll();

    [Authorize]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<CityDTO> GetAllCitiesNoPage(
        [Service] ICityService service)
        => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<CityDTO> GetCityById(
        int id,
        [Service] ICityService service)
        => service.GetById(id);

}
