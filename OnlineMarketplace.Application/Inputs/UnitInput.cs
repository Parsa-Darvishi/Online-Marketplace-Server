using HotChocolate.Types;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public class CreateNewUnitInput
{
    public string UnitName { get; set; } = default!;
}

//[InputObjectType]
public class UpdateUnitInput
{
      public int Id { get; set; }
    public string UnitName { get; set; } = default!;
}