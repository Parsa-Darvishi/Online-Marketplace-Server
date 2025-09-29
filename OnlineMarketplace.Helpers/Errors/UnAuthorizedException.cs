namespace OnlineMarketplace.Helpers.Errors;

public class UnAuthorizedException : Exception
{
    public UnAuthorizedException()
    {
        
    }

    public override string Message => "کاربر وارد شده فاقد دسترسی می‌باشد.";
}
