namespace OnlineMarketplace.Application.DTOs;

public class ProvinceDTO : BaseDTO
{
    public string Name { get; set; } = default!;
    public virtual ICollection<CityDTO> Cities { get; set; } = [];
    public string PrefixNumber { get; set; } = default!;

}
