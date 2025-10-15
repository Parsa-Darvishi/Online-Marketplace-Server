using OnlineMarketplace.Domain.Enums;

namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class UserProfileDTO : BaseDTO
{
    public int UserId { get; set; }
    public UserDTO User { get; set; } = default!;

    public string FirstName { get; set; } = default!;
    public string LastName { get; set; } = default!;
    public string NationalCode { get; set; } = default!;
    public DateOnly BirthDate { get; set; }
    public GenderEnum? Gender { get; set; }
    public string AvatarUrl { get; set; } = default!;
    public RegisterType RegisteredBy { get; set; }
}
