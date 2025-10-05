using System.Linq;
using System.Threading.Tasks;

namespace Prabodh_Satyal.Data
{
    public interface IRepository<T> where T : class
    {
        Task AddAsync(T entity);
        Task<T> FindAsync(int id);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task SaveChangesAsync();
        IQueryable<T> GetAll();
        Task<T> GetByIdAsync(object value);
        Task DeleteAsync(int id);
    }
}