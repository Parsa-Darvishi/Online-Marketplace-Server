using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ProductFeatureQueries
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductFeatureDTO> GetAllProductFeatures(
    [Service] IProductFeatureService service)
    => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductFeatureDTO> GetAllProductFeaturesNoPage(
        [Service] IProductFeatureService service)
        => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [Authorize]
    public static IQueryable<ProductFeatureDTO> GetProductFeatureById(
        int id,
        [Service] IProductFeatureService service)
        => service.GetById(id);
}
