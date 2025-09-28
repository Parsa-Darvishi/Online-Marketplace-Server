
using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Domain.DBModels;

public class Vendor : BaseModel
{
    public string VendorName { get; set; } = default!;
    public Personality Personality { get; set; }
    public virtual City City { get; set; } = default!;
    public int CityId { get; set; }
    public string Address { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string? MobileNumber { get; set; }
    public string? NationalCode { get; set; }
    public string? NationalId { get; set; }
    public string? EconomicCode { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? PostalCode { get; set; }
    public virtual ICollection<User> Users { get; set; } = [];
}
