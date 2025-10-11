namespace OnlineMarketplace.Application.Inputs;

public record CreateNewFeatureInput
{
    public string Name { get; set; } = default!;
}

public record UpdateFeatureInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

