using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors
{
    public class InvalidStringTypeException : Exception
    {
        public string TypeName { get; }

        public InvalidStringTypeException(string typeName)
        {
            TypeName = typeName;
        }

        public override string Message =>
            ErrorMessages.InvalidStringType(TypeName);
    }
}
