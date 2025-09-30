
using System.ComponentModel.DataAnnotations.Schema;

namespace OnlineMarketplace.Domain.DBModels
{
    public class ProductCategory : BaseModel
    {
        public string Name { get; set; } = default!;

        public string Slug { get; set; } = default!;

        public int Level { get; set; } = 1;

        public int SortOrder { get; set; }

        public int? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public virtual ProductCategory? Parent { get; set; }
        [ForeignKey(nameof(ParentId))]
        public virtual ICollection<ProductCategory> Children { get; set; } = [];

    }
}
