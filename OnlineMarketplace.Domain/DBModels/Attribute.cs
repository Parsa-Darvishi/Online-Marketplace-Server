namespace OnlineMarketplace.Domain.DBModels;

public class Attribute : BaseModel
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }
    public bool IsFilterable { get; set; }
    public virtual Category Category { get; set; }
}
