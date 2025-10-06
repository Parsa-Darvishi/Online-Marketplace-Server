namespace OnlineMarketplace.Helpers.Errors;

public class RestrictedUpdateException : Exception
{
    private readonly RestrictedUpdateReason _reason;

    public RestrictedUpdateException(RestrictedUpdateReason reason)
    {
        _reason = reason;
    }

    public override string Message => _messages.GetValueOrDefault(_reason, _messages[RestrictedUpdateReason.None]);

    private readonly IReadOnlyDictionary<RestrictedUpdateReason, string> _messages =
        new Dictionary<RestrictedUpdateReason, string>()
    {
        { RestrictedUpdateReason.None, "خطای نامشخص در به روز رسانی داده." },
        { RestrictedUpdateReason.CycleJoin, "خطا در به روز رسانی به دلیل ارتباط دایره وار." }
    };
}

public enum RestrictedUpdateReason
{
    None,
    CycleJoin,
}
