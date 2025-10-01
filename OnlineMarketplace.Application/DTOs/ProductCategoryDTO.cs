using OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Application.DTOs;

public class ProductCategoryDTO : BaseDTO
{
    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public int Level { get; set; } = 1;

    public int SortOrder { get; set; }

    public int? ParentId { get; set; }

    public virtual ProductCategoryDTO? Parent { get; set; }
    public virtual ICollection<ProductCategoryDTO> Children { get; set; } = [];
}
