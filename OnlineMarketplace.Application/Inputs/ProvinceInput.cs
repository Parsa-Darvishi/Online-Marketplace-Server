using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProvinceInput
{
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;

}

//[InputObjectType]
public record UpdateProvinceInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;
}
