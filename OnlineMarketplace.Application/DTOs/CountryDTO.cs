namespace OnlineMarketplace.Application.DTOs;

public class CountryDTO : BaseDTO
{
    public string Name { get; set; } = default!;
    public ICollection<ProvinceDTO> Provinces { get; set; } = [];
}
