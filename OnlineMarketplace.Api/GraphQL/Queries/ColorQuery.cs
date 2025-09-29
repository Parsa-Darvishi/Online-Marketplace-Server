using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries
{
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
            int id,
            [Service] IColorService service)
            => service.GetById(id);
    }
}
