using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class NotFoundException(
    string entityName, int entityId) : Exception
{
    public string EntityName { get; } = entityName;

    public int EntityId { get; } = entityId;

    public override string Message => $"'{TranslateDictionary.EntityNameTranslations.GetValueOrDefault(EntityName)}' مورد نظر با شناسه '{EntityId}' یافت نشد.";
}
