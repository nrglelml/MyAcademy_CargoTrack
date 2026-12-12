using CargoTrack.DataAccess.Common;
using CargoTrack.DataAccess.Context;
using CargoTrack.Entity.Entities.Common;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CargoTrack.DataAccess.Repositories.GenericRepositories
{
    public class GenericRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        protected readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        protected DbSet<TEntity> Table => _context.Set<TEntity>();

        public async Task<List<TEntity>> GetAllAsync()
            => await Table.AsNoTracking().ToListAsync();

        
        public async Task<TEntity?> GetByIdAsync(Guid id)
            => await Table.FirstOrDefaultAsync(e => e.Id == id);

        public async Task<List<TEntity>> WhereAsync(Expression<Func<TEntity, bool>> predicate)
            => await Table.AsNoTracking().Where(predicate).ToListAsync();

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate)
            => await Table.FirstOrDefaultAsync(predicate);

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate)
            => await Table.AnyAsync(predicate);

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null)
            => predicate is null ? await Table.CountAsync() : await Table.CountAsync(predicate);

        public async Task<PagedResult<TEntity>> GetPagedAsync(int pageNumber, int pageSize,
            Expression<Func<TEntity, bool>>? predicate = null,
            Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null)
        {
            IQueryable<TEntity> query = Table.AsNoTracking();

            if (predicate is not null)
                query = query.Where(predicate);

            query = orderBy is not null
                ? orderBy(query)
                : query.OrderByDescending(e => e.CreatedDate);

            return await query.ToPagedResultAsync(pageNumber, pageSize);
        }

        public async Task AddAsync(TEntity entity) => await Table.AddAsync(entity);

        public async Task AddRangeAsync(IEnumerable<TEntity> entities) => await Table.AddRangeAsync(entities);

        public virtual void Update(TEntity entity) => Table.Update(entity);

        public virtual void Remove(TEntity entity) => Table.Remove(entity);
    }
}

