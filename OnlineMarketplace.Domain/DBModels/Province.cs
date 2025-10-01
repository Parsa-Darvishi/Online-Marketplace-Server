
namespace OnlineMarketplace.Domain.DBModels;

public class Province : BaseModel
{
    public string Name { get; set; } = default!;
    public string PrefixNumber { get; set; } = default!;
    public virtual ICollection<City> Cities { get; set; } = [];
}
