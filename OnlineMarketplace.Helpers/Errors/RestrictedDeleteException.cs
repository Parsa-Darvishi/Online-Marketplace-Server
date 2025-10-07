using OnlineMarketplace.Helpers.Source;

namespace OnlineMarketplace.Helpers.Errors;

public class RestrictedDeleteException : Exception
{
    private readonly string _entityName;
    private readonly string FieldName;
    public RestrictedDeleteException(string entityName, string fieldName)
    {
        _entityName = entityName;
        FieldName = fieldName;
    }   

    public override string Message
    {
        get
        {
            var fieldName = TranslateDictionary.EntityNameTranslations.GetValueOrDefault(FieldName);
            var entityName = TranslateDictionary.EntityNameTranslations.GetValueOrDefault(_entityName);
            return $"برای حذف '{entityName}' ابتدا باید '{fieldName}' را حذف نمایید.";
        }
    }
}
