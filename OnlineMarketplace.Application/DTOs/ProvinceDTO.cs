using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class ProvinceDTO : BaseDTO
{
    public int CountryId { get; set; }
    public CountryDTO Country { get; set; } = default!;
    public string Name { get; set; } = default!;
    public virtual ICollection<CityDTO> Cities { get; set; } = [];
    public string PrefixNumber { get; set; } = default!;

}
