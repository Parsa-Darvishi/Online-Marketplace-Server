using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Interfaces;

namespace OnlineMarketplace.Api.GraphQL.Nodes;

[ObjectType<ProductDTO>]
public static partial class ProductNode
{
    static partial void Configure(IObjectTypeDescriptor<ProductDTO> descriptor)
    {
        descriptor.Ignore(x => x.ImageAdresses);
    }

    public static ICollection<Uri> GetUrisAsync(
        [Parent] ProductDTO product,
        IProductService service,
        HttpContext httpContext)
    {
        var uris = new List<Uri>();
        foreach (var imageAddress in product.ImageAdresses)
            uris.Add(new($"http://{httpContext.Request.Host}/api/products/{product.Id}/image/{imageAddress}"));

        return uris;
    }
}
