using BE.TodoApp.NTier.Entities.Domains;
using BE.TodoAppNTier.DataAccess.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.DataAccess.UnitOfWork
{
    public interface IUow
    {
        IRepository<T> GetRepository<T>() where T : BaseEntitiy;
        Task SaveChanges();
    }
}
