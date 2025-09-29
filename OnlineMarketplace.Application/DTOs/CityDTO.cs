namespace OnlineMarketplace.Application.DTOs;

public class CityDTO : BaseDTO
{
    public virtual ProvinceDTO Province { get; set; } = default!;
    public int ProvinceId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string PrefixNumber { get; set; } = default!;
    public virtual ICollection<VendorDTO> Vendors { get; set; } = [];
}
