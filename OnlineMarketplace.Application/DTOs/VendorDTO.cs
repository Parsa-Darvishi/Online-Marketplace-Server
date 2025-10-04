using HotChocolate.Types;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class VendorDTO : BaseDTO
{
    public string VendorName { get; set; } = default!;
    public Personality Personality { get; set; }
    public virtual CityDTO City { get; set; } = default!;
    public int CityId { get; set; }
    public string Address { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string? MobileNumber { get; set; }
    public string? NationalCode { get; set; }
    public string? NationalId { get; set; }
    public string? EconomicCode { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? PostalCode { get; set; }
    public virtual ICollection<UserDTO> Users { get; set; } = [];
}
