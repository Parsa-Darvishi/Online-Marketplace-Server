using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public class CreateNewProvinceInput
{
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;

}

//[InputObjectType]
public class UpdateProvinceInput
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;

}
