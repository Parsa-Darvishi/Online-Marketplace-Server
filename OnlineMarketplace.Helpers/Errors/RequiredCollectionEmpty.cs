using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class RequiredCollectionEmptyException : Exception
{
    public string EntityName { get; }
    public string CollectionName { get; }

    public RequiredCollectionEmptyException(string entityName, string collectionName)
    {
        EntityName = entityName;
        CollectionName = collectionName;
    }

    public override string Message =>
        ErrorMessages.RequiredCollectionEmpty(EntityName, CollectionName);
}
