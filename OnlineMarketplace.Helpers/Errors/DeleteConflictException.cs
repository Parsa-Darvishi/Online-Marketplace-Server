using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class DeleteConflictException : Exception
{
    public string EntityName { get; }
    public int EntityId { get; }

    public DeleteConflictException(string entityName, int entityId)
    {
        EntityName = entityName;
        EntityId = entityId;
    }

    public override string Message =>
        $"{TranslateDictionary.EntityNameTranslations.GetValueOrDefault(EntityName)} با شناسه {EntityId} نمی‌تواند حذف شود زیرا در جایی دیگر استفاده شده است.";
}
