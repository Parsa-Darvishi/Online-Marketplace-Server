namespace OnlineMarketplace.Application.Inputs;

public class CreateNewBrandInput
{
    public string Name { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}
public class UpdateBrandInput
{
    public int BrandId { get; set; }
    public string Name { get; set; }
    public DateTime CreateAt { get; set; }
    public DateTime UpdateAt { get; set; }
}

