namespace OnlineMarketplace.Domain.DBModels;

public class Brand : BaseModel 
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
