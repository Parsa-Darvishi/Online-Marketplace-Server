using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class DependedObjectsNotFound(
    string entityName,
    string dependedEntityName) : Exception
{
    public string EntityName { get; } = entityName;
    public string DependedEntityName { get; } = dependedEntityName;

    public override string Message
    {
        get
        {
            var entity = TranslateDictionary.EntityNameTranslations
                .GetValueOrDefault(EntityName, EntityName);

            var dependedEntity = TranslateDictionary.EntityNameTranslations
                .GetValueOrDefault(DependedEntityName, DependedEntityName);

            return $"'{entity}' به دلیل وابستگی به '{dependedEntity}' پیدا نشد.";
        }
    }
}
