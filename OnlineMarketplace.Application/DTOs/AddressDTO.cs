namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class AddressDTO : BaseDTO
{

    public string PostalCode { get; set; } = default!;
    public string AddressLine { get; set; } = default!;
    public bool IsDefault { get; set; }

    public int CountryId { get; set; }
    public CountryDTO Country { get; set; } = default!;
    public int ProvinceId { get; set; }
    public ProvinceDTO Province { get; set; } = default!;
    public int CityId { get; set; }
    public CityDTO City { get; set; } = default!;
    public int UserId { get; set; }
    public UserDTO User { get; set; } = default!;

}
