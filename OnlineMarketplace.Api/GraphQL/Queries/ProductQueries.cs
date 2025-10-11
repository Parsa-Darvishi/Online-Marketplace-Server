using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ProductQueries
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductDTO> GetAllProducts(
    [Service] IProductService service)
    => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductDTO> GetAllProductsNoPage(
        [Service] IProductService service)
        =>  service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [Authorize]
    public static IQueryable<ProductDTO> GetProductById(
        int id,
        [Service] IProductService service)
        => service.GetById(id);
}

