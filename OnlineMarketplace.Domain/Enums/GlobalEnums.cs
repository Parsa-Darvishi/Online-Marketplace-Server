namespace OnlineMarketplace.Domain.Enums;

public enum UserTypeEnum : byte
{
    Customer = 0,
    Vendor = 2,
    Marketer = 4,
    Admin = 16,
}

public enum RegisterType : byte
{
    Self,
    Admin,
    System
}

public enum Theme : byte
{
    Light,
    Dark,
}

public enum GenderEnum: byte
{
    Other = 0,
    Male = 1,
    Female = 2,
}

public enum Personality
{
    Real,
    Legal
}
public enum VendorStatus
{
    NotConfirmed,
    Confirmed,
    Blocked,
}

public enum ActiveStatus : byte
{
    Active,
    Inactive,
}

public enum UserActiveStatus
{
    Active,
    Inactive,
    Banned
}

public enum Actions : byte
{
    Create = 1,
    Read = 2,
    Update = 4,
    Delete = 8,
    Approve = 16,
    Export = 32,
}

public enum NotificationType : byte
{
    Info,
    Success,
    Warning,
    Error
}