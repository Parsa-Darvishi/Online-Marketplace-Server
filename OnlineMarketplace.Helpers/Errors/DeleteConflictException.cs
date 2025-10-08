using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors
{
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
            ErrorMessages.DeleteConflict(EntityName, EntityId);
    }
}
