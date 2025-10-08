using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public class FeatureQueries
{
    [Authorize]
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<FeatureDTO> GetAllCities(
       [Service] IFeatureService service)
       => service.GetAll();

    [Authorize]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    public static IQueryable<FeatureDTO> GetAllCitiesNoPage(
        [Service] IFeatureService service)
        => service.GetAll();

    public static IQueryable<FeatureDTO> GetFeatureById(
        int id,
        [Service] IFeatureService service)
        => service.GetById(id);
}
