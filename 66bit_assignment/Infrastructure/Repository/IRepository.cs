namespace Infrastructure.Repository
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task<List<T>> GetAllAsync(CancellationToken ct = default);

        Task<T?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task AddAsync(T entity, CancellationToken ct = default);

        void Update(T entity);

        void Delete(T entity);

        Task SaveChangesAsync(CancellationToken ct = default);
    }
}
