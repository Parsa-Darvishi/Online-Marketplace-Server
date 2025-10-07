using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class InvalidStringTypeException(
    string typeName) : Exception
{
    private readonly string _entityName = typeName;

    public override string Message
    {
        get
        {
            var translatedEntity = TranslateDictionary.EntityNameTranslations
                                   .GetValueOrDefault(_entityName, _entityName);

            return $"این موجودیت '{translatedEntity}' نمی‌تواند خالی یا نال باشد.";
        }
    }
}
