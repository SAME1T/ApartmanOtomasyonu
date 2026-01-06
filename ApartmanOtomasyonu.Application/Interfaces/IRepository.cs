using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;
using ApartmanOtomasyonu.Domain.Common;

namespace ApartmanOtomasyonu.Application.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(long id);
        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
    }
}
