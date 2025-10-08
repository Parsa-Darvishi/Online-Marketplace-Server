namespace OnlineMarketplace.Application.Inputs;

public class CreateNewFeatureInput
{
    public string Name { get; set; } = default!;
}

public class UpdateFeatureInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

