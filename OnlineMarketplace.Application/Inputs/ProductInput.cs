namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductInput
{
    public ICollection<string> ImageAddresses { get; set; } = [];
    public string ThumbnailAddress { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int ColorId { get; set; }
    public ICollection<int> TagIds { get; set; } = [];
}

//[InputObjectType]
public record UpdateProductInput
{
    public int Id { get; set; }
    public ICollection<string> ImageAddresses { get; set; } = [];
    public string ThumbnailAddress { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int ColorId { get; set; }
    public ICollection<int> TagIds { get; set; } = [];
}

public record ProductInput 
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
}
