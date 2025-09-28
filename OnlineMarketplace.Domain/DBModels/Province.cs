
namespace OnlineMarketplace.Domain.DBModels;

public class Province : BaseModel
{
    public string Name { get; set; } = string.Empty;
    public virtual ICollection<City> Cities { get; set; } = default!;
}
