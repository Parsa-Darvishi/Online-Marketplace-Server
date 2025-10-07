using HotChocolate.Authorization;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
using OnlineMarketplace.Api.Extentions;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class ColorQuery
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetAllColors(    
        [Service] IColorService service,
        [CurrentUserGlobalState] CurrentUser currentUser)    
        => service.GetAll();
    
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetAllColorsNoPage(
    [Service] IColorService service)
    => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetColorById(
        int id,
        [Service] IColorService service)
        => service.GetById(id);

}