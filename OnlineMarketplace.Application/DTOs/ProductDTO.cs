using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProductDTO : BaseDTO
{
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string Slug { get; set; } = default!;

    public virtual ICollection<ProductFeatureDTO> Features { get; set; } = [];

    public int CategoryId { get; set; }
    public virtual ProductCategoryDTO Category { get; set; } = default!;

    public int ColorId { get; set; }
    public virtual ColorDTO Color { get; set; } = default!;

    public int UnitId { get; set; }
    public virtual UnitDTO Unit { get; set; } = default!;

    public virtual ICollection<TagDTO> Tags { get; set; } = default!;

    public ICollection<string> ImageAddressses { get; set; } = [];

    public string ThumbnailAdress { get; set; } = default!;

    //public ICollection<Uri> ImageUris =>
    //    ImageAddresses.Select(address => new Uri($"/images/{address}", UriKind.Absolute)).ToList();

    //public Uri ThumbnailUri => new($"/images/{ThumbnailAddress}", UriKind.Relative);
}