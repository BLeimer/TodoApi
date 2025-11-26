using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Todo.Core;
using Todo.Core.Entities;

namespace Todo.Data
{
    public class Repository<TEntity> : IRepository <TEntity> where TEntity : class
    {
        private readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
            var query = _context.Set<TEntity>().AsQueryable();

            var propIsDeleted = typeof(TEntity).GetProperty("IsDeleted");

            if (propIsDeleted != null)
            {
                query = query.Where(e =>
                    EF.Property<bool>(e, "IsDeleted") == false
                );
            }

            return await query.ToListAsync();
        }


        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _context.Set<TEntity>().FindAsync(id);
        }

        public async Task AddAsync(TEntity item)
        {
            _context.Set<TEntity>().Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TEntity item)
        {
            var propUpdatedAt = typeof(TEntity).GetProperty("UpdatedAt");

            if (propUpdatedAt != null)
                propUpdatedAt.SetValue(item, DateTime.UtcNow);

            _context.Set<TEntity>().Update(item);
            await _context.SaveChangesAsync();
        }


        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<TEntity>().FindAsync(id);

            if (entity == null) return;

            var propIsDeleted = typeof(TEntity).GetProperty("IsDeleted");
            var propDeletedAt = typeof(TEntity).GetProperty("DeletedAt");

            if (propIsDeleted != null && propDeletedAt != null)
            {
                propIsDeleted.SetValue(entity, true);
                propDeletedAt.SetValue(entity, DateTime.UtcNow);

                _context.Set<TEntity>().Update(entity);
            }
            else
            {
                _context.Set<TEntity>().Remove(entity);
            }

            await _context.SaveChangesAsync();
        }

    }
}

