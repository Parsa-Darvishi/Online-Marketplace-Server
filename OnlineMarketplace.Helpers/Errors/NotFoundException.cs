using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class NotFoundException(
    string entityName, int entityId) : Exception
{
    public string EntityName { get; } = entityName;

    public int EntityId { get; } = entityId;

    public override string Message
    {
        get 
        {
            var entityName = TranslateDictionary.EntityNameTranslations
                .GetValueOrDefault(EntityName, EntityName);

            return ErrorMessages.NotFound(entityName: entityName, entityId: EntityId);
        }
    }

}
