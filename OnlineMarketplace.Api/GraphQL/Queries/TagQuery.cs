using HotChocolate.Authorization;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Queries;

[QueryType]
public static class TagQuery
{
    [UsePaging]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<TagDTO> GetAllTags(
     [Service] ITagService service)
     => service.GetAll();

    [UseFirstOrDefault]
    [UseProjection]
    [UseFiltering]
    [UseSorting]
    [Authorize]
    public static IQueryable<TagDTO> GetTagById(
        [ID] int id,
        [Service] ITagService service)
        => service.GetById(id);

}
