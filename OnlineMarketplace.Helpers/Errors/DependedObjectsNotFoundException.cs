using OnlineMarketplace.Helpers.Source;
namespace OnlineMarketplace.Helpers.Errors
{
    public class DependedObjectsNotFoundException : Exception
    {
        public string EntityName { get; }
        public string DependedEntityName { get; }

        public DependedObjectsNotFoundException(string entityName, string dependedEntityName)
        {
            EntityName = entityName;
            DependedEntityName = dependedEntityName;
        }

        public override string Message =>
            ErrorMessages.DependedObjectNotFound(EntityName, DependedEntityName);
    }
}