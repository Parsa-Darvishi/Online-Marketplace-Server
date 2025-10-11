using HotChocolate.Types;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class CityDTO : BaseDTO
{
    public string Name { get; set; } = default!;
    public int ProvinceId { get; set; }
    public virtual ProvinceDTO Province { get; set; } = default!;
    public virtual ICollection<VendorDTO> Vendors { get; set; } = default!;
}
