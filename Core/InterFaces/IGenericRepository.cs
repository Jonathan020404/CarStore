
using Core.Entities;

namespace Core.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    void Add(T Enteties);
    void Delete(T Enteties);
    Task<IReadOnlyList<T>> ListAllAsync();
    Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
    Task<T?> FindIdByAsync(int Id);
    void Update(T Enteties);
    Task<bool> SaveAllAsync();
}
