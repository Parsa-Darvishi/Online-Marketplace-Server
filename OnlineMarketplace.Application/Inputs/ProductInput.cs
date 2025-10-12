using Microsoft.EntityFrameworkCore.Storage.Json;

namespace OnlineMarketplace.Application.Inputs;

//[InputObjectType]
public record CreateNewProductInput
{
    public string ThumbnailAddress { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int ColorId { get; set; }
    public ICollection<int> TagIds { get; set; } = new List<int>();
    public ICollection<string> ImageAddresses { get; set; } = new List<String>();
    public ICollection<ProductFeatureInput> ProductFeatures { get; set; } = new List<ProductFeatureInput>();
}

//[InputObjectType]
public record UpdateProductInput
{
    public int Id { get; set; }
    public string ThumbnailAddress { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int ColorId { get; set; }
    public ICollection<int> TagIds { get; set; } = new List<int>();
    public ICollection<string> ImageAddresses { get; set; } = new List<string>();
    public ICollection<ProductFeatureInput> ProductFeatures { get; init; } = new List<ProductFeatureInput>();
}

public record ProductInput 
{
    public string ThumbnailAddress { get; set; } = default!;
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public int CategoryId { get; set; }
    public int UnitId { get; set; }
    public int ColorId { get; set; }
    public ICollection<int> TagIds { get; set; } = new List<int>();
    public ICollection<string> ImageAddresses { get; set; } = new List<string>();
    public ICollection<ProductFeatureInput> ProductFeatures { get; set; } = new List<ProductFeatureInput>();
}
