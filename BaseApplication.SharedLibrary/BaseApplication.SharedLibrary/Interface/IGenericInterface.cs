using BaseApplication.SharedLibrary.Responses;
using System.Linq.Expressions;
namespace BaseApplication.SharedLibrary.Interface
{
    internal interface IGenericInterface<T> where T : class
    {
        Task<Response> CreateAsync(T entity);
        Task<Response> UpdateAsync(T entity);
        Task<Response> DeleteAsync(T entity);
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> FindByIdAsync(int Id);
        Task<T> GetByAsync(Expression<Func<T,bool>> predicate);
    }
}
