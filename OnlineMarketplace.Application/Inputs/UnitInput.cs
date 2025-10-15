namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewUnitInput
{
    public string Name { get; set; } = default!;
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}

//[InputObjectType]
public record UpdateUnitInput
{
    public int UnitId { get; set; }
    public string Name { get; set; } = default!;
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}