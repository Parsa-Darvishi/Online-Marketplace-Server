namespace OnlineMarketplace.Application.DTOs;

public class ProvinceDTO
{
    public string Name { get; set; } = string.Empty;
    public virtual ICollection<CityDTO> Cities { get; set; } = default!;
}
