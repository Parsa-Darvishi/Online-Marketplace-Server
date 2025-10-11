namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewUnitInput
{
    public string UnitName { get; set; } = default!;
}

//[InputObjectType]
public record UpdateUnitInput
{
      public int Id { get; set; }
    public string UnitName { get; set; } = default!;
}