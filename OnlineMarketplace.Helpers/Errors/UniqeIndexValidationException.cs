using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors
{
    public class UniqueIndexValidationException : Exception
    {
        public string EntityName { get; }
        public string PropertyName { get; }

        public UniqueIndexValidationException(string entityName, string propertyName)
        {
            EntityName = entityName;
            PropertyName = propertyName;
        }

        public override string Message =>
            ErrorMessages.UniqueIndexValidation(EntityName, PropertyName);
    }
}
