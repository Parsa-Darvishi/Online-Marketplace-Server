namespace OnlineMarketplace.Helpers.Errors;

public class InvalidNameException : Exception
{
    public override string Message => $"نام وارد شده معتبر نمیباشد.";
}
