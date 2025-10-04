using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ProductCategoryQueries
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductCategoryDTO> AllProductCategories(
        [Service] IProductCategoryService service)
        => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductCategoryDTO> GetAllProductCategoriesNoPage(
        [Service] IProductCategoryService service)
        => service.GetAll();

    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static async Task<List<ProductCategoryTreeDTO>> GetAllProductCategoryTree(
        [Service] IProductCategoryService service,
        CancellationToken ct)
        => await service.GetAllTreeAsync(ct);

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ProductCategoryDTO> GetProductCategoryById(
        int id,
        [Service] IProductCategoryService service)
        => service.GetById(id);

}
