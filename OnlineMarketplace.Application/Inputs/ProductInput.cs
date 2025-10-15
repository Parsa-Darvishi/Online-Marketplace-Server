namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductInput
{
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public bool IsReturnable { get; set; }
    public DateTime Createt { get; set; }
    public DateTime UpdateAt { get; set; }
}

//[InputObjectType]
public record UpdateProductInput
{
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public bool IsReturnable { get; set; }
    public DateTime Createt { get; set; }
    public DateTime UpdateAt { get; set; }
}

public record ProductInput 
{
    public int CategoryId { get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; }
    public string NameFa { get; set; }
    public string Description { get; set; }
    public bool IsReturnable { get; set; }
    public DateTime Createt { get; set; }
    public DateTime UpdateAt { get; set; }
}
