using System.Security.Cryptography;
using System.Text;

namespace OnlineMarketplace.Helpers.Security;

public class HashHelper
{
    public static string ComputeHas256(string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        var hashBytes = SHA256.HashData(bytes);
        return Convert.ToBase64String(hashBytes); 
    }

    private const string SecretKey = "mCJT1566HrzzZos5YLKwOuCm2Nop0hK4VT2P2C/FVCg=";

    public static string ComputeHmac(string message)
    {
        var keyBytes = Encoding.UTF8.GetBytes(SecretKey);
        var messageBytes = Encoding.UTF8.GetBytes(message);

        using var hmac = new HMACSHA256(keyBytes);
        var hashBytes = hmac.ComputeHash(messageBytes);
        return Convert.ToBase64String(hashBytes);
    }
}
