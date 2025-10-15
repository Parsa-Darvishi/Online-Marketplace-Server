using HotChocolate.Types;
using Microsoft.Identity.Client;

namespace OnlineMarketplace.Application.DTOs;

//[ObjectType]
//public class ProductDTO : BaseDTO
//{
//    public string Title { get; set; } = default!;
//    public string Description { get; set; } = default!;
//    public string Slug { get; set; } = default!;

//    public virtual ICollection<ProductFeatureDTO> Features { get; set; } = new List<ProductFeatureDTO>();

//    public int CategoryId { get; set; }
//    public virtual ProductCategoryDTO Category { get; set; } = default!;

//    public int ColorId { get; set; }
//    public virtual ColorDTO Color { get; set; } = default!;

//    public int UnitId { get; set; }
//    public virtual UnitDTO Unit { get; set; } = default!;

//    public virtual ICollection<TagDTO> Tags { get; set; } = default!;

//    public ICollection<string> ImageAddresses { get; set; } = [];

//    public string ThumbnailAddress { get; set; } = default!;
//}

public class ProductDTO
{
    public int CategoryId {  get; set; }
    public int BrandId { get; set; }
    public string Name { get; set; }
    public string NameFa {  get; set; }
    public string Description { get; set; }
    public bool IsReturnable { get; set; }
    public DateTime Createt { get; set; }
    public DateTime UpdateAt { get; set; }
}