using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class UniqueIndexValidationException(
    string entityName,
    string propertyName) : Exception
{
    private string EntityName { get; } = entityName;
    private string PropertyName { get; } = propertyName;

    public override string Message
    {
        get
        {
            var entity = TranslateDictionary
                .EntityNameTranslations
                .GetValueOrDefault(EntityName, EntityName);
            
            var property = TranslateDictionary
                .EntityNameTranslations
                .GetValueOrDefault(PropertyName, PropertyName); 

            return $"برای '{entity}' مقدار {property} باید یکتا باشد. ";
        }

    }
}