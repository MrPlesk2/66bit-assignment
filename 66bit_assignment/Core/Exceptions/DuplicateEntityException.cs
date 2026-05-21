namespace Core.Exceptions
{
    public class DuplicateEntityException : Exception
    {
        public DuplicateEntityException(string entityName, string fieldName, object fieldValue)
            : base($"{entityName} with {fieldName} '{fieldValue}' already exists")
        {
            EntityName = entityName;
            FieldName = fieldName;
            FieldValue = fieldValue;
        }

        public string EntityName { get; }
        public string FieldName { get; }
        public object FieldValue { get; }
    }
}
