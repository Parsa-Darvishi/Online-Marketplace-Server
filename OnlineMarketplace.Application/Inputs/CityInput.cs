using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

[InputObjectType]
public class CreateNewCityInput
{
    public int ProvinceId { get; set; }
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;
}

[InputObjectType]
public class UpdateCityInput
{
    public int Id { get; set; }
    public int ProvinceId { get; set; }
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;
}
