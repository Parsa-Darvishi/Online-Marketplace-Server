namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductFeatureInput
{
    public int ProductId { get; set; }
    public int FeatureId { get; set; }
    public string Value { get; set; } = default!;
}

//[InputObjectType]
public record UpdateProductFeatureInput
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int FeatureId { get; set; }
    public string Value { get; set; } = default!;
}

public record ProductFeatureInput
{
    public int FeatureId { get; set; }
    public string Value { get; set; } = default!;
    //public int Id { get; set; }
}