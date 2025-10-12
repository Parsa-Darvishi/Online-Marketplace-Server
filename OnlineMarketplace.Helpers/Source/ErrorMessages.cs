using System.Runtime.CompilerServices;

namespace OnlineMarketplace.Helpers.Source
{
    public static class ErrorMessages
    {
        private static string T(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return key;

            var dict = TranslateDictionary.EntityNameTranslations;
            if (dict.TryGetValue(key, out var value))
                return value;

            if (key.EndsWith("DTO", StringComparison.OrdinalIgnoreCase))
            {
                var noDto = key[..^3];
                if (dict.TryGetValue(noDto, out value))
                    return value;
            }

            return key;
        }

        private static string Template([CallerMemberName] string methodName = "")
        {
            var dict = TranslateDictionary.EntityNameTranslations;
            return dict.TryGetValue(methodName, out var template)
                ? template
                : methodName;
        }

        public static string UniqueIndex(string entity, string property)
            => string.Format(Template(), T(entity), T(property));

        public static string DependedObjectNotFound(string entity, string dependedEntity)
            => string.Format(Template(), T(entity), T(dependedEntity));

        public static string RestrictedDelete(string entityName, string fieldName)
            => string.Format(Template(), T(entityName), T(fieldName));

        public static string UniqueIndexValidation(string entityName, string propertyName)
            => string.Format(Template(), T(entityName), T(propertyName));

        public static string NotFound(string entityName, int entityId)
            => string.Format(Template(), T(entityName), entityId);

        public static string InvalidStringType(string typeName)
            => string.Format(Template(), T(typeName));

        public static string DeleteConflict(string entityName, int entityId)
            => string.Format(Template(), T(entityName), entityId);

        public static string DependedObjectCountMismatch(string dependedEntity, string entity, int inputCount, int dbCount)
            => string.Format(Template(), T(dependedEntity), T(entity), inputCount, dbCount);

        public static string RequiredCollectionEmpty(string entityName, string collectionName)
        {
            return string.Format(Template(), T(entityName),T(collectionName));
        }
    }
}
