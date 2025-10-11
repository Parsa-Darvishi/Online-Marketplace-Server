namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewCityInput
{
    public int ProvinceId { get; set; }
    public string Name { get; set; } = default!;
}

//[InputObjectType]
public record UpdateCityInput
{
    public int Id { get; set; }
    public int ProvinceId { get; set; }
    public string Name { get; set; } = default!;
}
