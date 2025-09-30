using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.Application.Services;

namespace OnlineMarketplace.Api.GraphQL.Queries;

public class ColorQuery
{
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetAllCities(
[Service] IColorService service)
=> service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<ColorDTO> GetCityById(
[ID] int id,
        [Service] IColorService service)
        => service.GetById(id);


public static IQueryable<ColorDTO> CetCityById9000(
    int id,
    IColorService service)
    {
        return service.GetById(id);
    }

}