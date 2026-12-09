using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Threading.Tasks;
using Core.Entities;

namespace Core.InterFaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        void Add(T Enteties);
        void Delete(T Enteties);
        Task<IReadOnlyList<T>> ListAllAsync();
        Task<IReadOnlyList<T>> ListAsync(ISpecifications<T> spec);
        Task<T?> FindIdByAsync(int Id);
        void Update(T Enteties);
        Task<bool> SaveAllAsync();
    }
}