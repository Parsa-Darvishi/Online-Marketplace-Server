using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors
{
    public class RestrictedDeleteException : Exception
    {
        public string EntityName { get; }
        public string FieldName { get; }

        public RestrictedDeleteException(string entityName, string fieldName)
        {
            EntityName = entityName;
            FieldName = fieldName;
        }

        public override string Message =>
            ErrorMessages.RestrictedDelete(EntityName, FieldName);
    }
}