using HotChocolate.Types;
using HotChocolate.Types.Relay;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class CityDTO : BaseDTO
{

    public virtual ProvinceDTO Province { get; set; } = default!;

    [ID<ProvinceDTO>]
    public int ProvinceId { get; set; }
    public string Name { get; set; } = default!;
    public virtual ICollection<VendorDTO> Vendors { get; set; } = default!;
}
