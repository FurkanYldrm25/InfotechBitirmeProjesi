using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace TarimETicaret.Data.Abstract
{
    public interface IGenericRepository<T> where T : class
    {
        //where T : class ifadesi sadece referans tipleri, yani bu projedeki entity sınıflarını kabul eder.
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> GetAllAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        Task<int> CountAsync();
        Task<int> SaveChangesAsync();
        IQueryable<T> GetQueryable();
    }
}
