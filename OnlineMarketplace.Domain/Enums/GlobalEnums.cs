using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineMarketplace.Domain.Enums;

public enum UserTypeEnum : byte
{
    Customer = 0,
    Vendor = 2,
    Marketer = 4,
    Admin = 16,
}

public enum GenderEnum: byte
{
    Unknown = 0,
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
    Inactive
}