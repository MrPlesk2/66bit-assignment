namespace Core.Exceptions
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException(string entityName, Guid id)
            : base($"{entityName} with ID {id} not found")
        {
            EntityName = entityName;
            EntityId = id;
        }

        public string EntityName { get; }
        public Guid EntityId { get; }
    }
}
