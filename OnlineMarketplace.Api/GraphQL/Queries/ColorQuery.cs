using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ColorQuery
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetAllColors(
        [Service] IColorService service)
        => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetColorById(
        [ID] int id,
        [Service] IColorService service)
        => service.GetById(id);

}