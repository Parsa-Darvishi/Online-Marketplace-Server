using HotChocolate.Types;
using OnlineMarketplace.Application.DTOs;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductFeatureInput
{
    public int ProductId { get; set; }
    public string Name { get; set; } = default!;
    public string Value { get; set; } = default!;
}

//[InputObjectType]
public record UpdateProductFeatureInput
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = default!;
    public string Value { get; set; } = default!;
}