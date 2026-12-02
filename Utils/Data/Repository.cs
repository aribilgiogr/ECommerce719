using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Utils.Data
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        private readonly DbContext context;
        private readonly DbSet<TEntity> set;

        public Repository(DbContext context)
        {
            this.context = context;
            set = context.Set<TEntity>();
        }

        public async Task<bool> AllAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
        {
            // where ?? (x => true): where boş (null) ise belirtilen tablodaki (set/entity) tüm kayıtları ifade eder.
            return await set.AllAsync(where ?? (x => true), cancellationToken);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
        {
            return await set.AnyAsync(where ?? (x => true), cancellationToken);
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? where = null, CancellationToken cancellationToken = default)
        {
            return await set.CountAsync(where ?? (x => true), cancellationToken);
        }

        public async Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
        {
            await set.AddAsync(entity, cancellationToken);
        }

        public async Task CreateAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
        {
            await set.AddRangeAsync(entities, cancellationToken);
        }

        public void Delete(TEntity entity)
        {
            set.Remove(entity);
        }

        public void Delete(IEnumerable<TEntity> entities)
        {
            set.RemoveRange(entities);
        }

        public void Delete(Expression<Func<TEntity, bool>>? where = null)
        {
            var entities = set.Where(where ?? (x => true));
            set.RemoveRange(entities);
        }

        public IQueryable<TEntity> Query(bool enableTracking = false)
        {
            return enableTracking ? set : set.AsNoTracking();
        }

        public void Update(TEntity entity)
        {
            set.Update(entity);
        }

        public void Update(IEnumerable<TEntity> entities)
        {
            set.UpdateRange(entities);
        }
    }
}
