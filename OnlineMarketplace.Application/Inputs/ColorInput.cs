namespace OnlineMarketplace.Application.Inputs;

public record CreateNewColorInput
{
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
}

public record UpdateColorInput
{
    public int Id { get; set; }
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
}