using BE.TodoApp.NTier.Entities.Domains;
using BE.TodoAppNTier.DataAccess.Contexts;
using BE.TodoAppNTier.DataAccess.Interfaces;
using BE.TodoAppNTier.DataAccess.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE.TodoAppNTier.DataAccess.UnitOfWork
{
    public class Uow : IUow
    {
        private readonly TodoContext _context;

        public Uow(TodoContext context)
        {
            _context = context;
        }

        public IRepository<T> GetRepository<T>() where T : BaseEntitiy
        {
            return new Repository<T>(_context);
        }

        public async Task SaveChanges()
        {
         await _context.SaveChangesAsync();
        }
    }
}
