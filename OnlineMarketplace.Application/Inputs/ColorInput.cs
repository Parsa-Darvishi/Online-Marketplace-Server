namespace OnlineMarketplace.Application.Inputs;

public class CreateNewColorInput
{
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
}

public class UpdateColorInput
{
    public int Id { get; set; }
    public string ColorName { get; set; } = default!;
    public string ColorCode { get; set; } = default!;
}