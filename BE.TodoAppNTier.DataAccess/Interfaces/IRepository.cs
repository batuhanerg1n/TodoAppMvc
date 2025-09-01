using BE.TodoApp.NTier.Entities.Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.DataAccess.Interfaces
{
    public interface IRepository<T> where T : BaseEntitiy
    {
        Task<List<T>> GetAll();
        Task<T> Find(object id);
        Task<T> GetByFilter(Expression<Func<T, bool>> filter, bool asNoTracking = false);
        Task Create(T entity);
        void Update(T entity, T uncahnged);
        void Remove(T entity);
        IQueryable<T> GetQuery();
        
    }
    
}
