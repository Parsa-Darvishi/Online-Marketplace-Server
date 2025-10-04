namespace OnlineMarketplace.Helpers.Errors;

public class InvalidStringTypeException(
    string typeName) : Exception
{
    public readonly string TypeName = typeName;

    public override string Message => $"'{TypeName}' وارد شده معتبر نمیباشد.";
}
