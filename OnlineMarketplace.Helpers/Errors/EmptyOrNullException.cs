using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class EmptyOrNullException(
    string entityName) : Exception
{
    private readonly string _entityName = entityName;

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
