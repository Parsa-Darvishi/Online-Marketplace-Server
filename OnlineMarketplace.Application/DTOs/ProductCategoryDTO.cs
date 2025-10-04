using HotChocolate.Types;
using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProductCategoryDTO : BaseDTO
{
    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public int Level { get; set; } = 1;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }

    public ProductCategoryDTO? Parent { get; set; }
}

[ObjectType]
public class ProductCategoryTreeDTO : ProductCategoryDTO
{
    public ICollection<ProductCategoryDTO> Children { get; set; } = new List<ProductCategoryDTO>();
}
