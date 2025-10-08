using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors
{
    public class EmptyOrNullException : Exception
    {
        private readonly string _entityName;

        public EmptyOrNullException(string entityName)
        {
            _entityName = entityName;
        }

        public override string Message
        {
            get
            {
                return ErrorMessages.InvalidStringType(_entityName);
            }
        }
    }
}
