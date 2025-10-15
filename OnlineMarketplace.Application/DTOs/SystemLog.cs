namespace OnlineMarketplace.Application.DTOs;

[ObjectType]
public class SystemLogDTO : BaseDTO
{
    public string Action { get; set; } = default!;
    public string? TableName { get; set; }
    public int? RecordId { get; set; }
    public string? IPAddress { get; set; }

    public int UserId { get; set; }
    public UserDTO User { get; set; } = default!;
}
