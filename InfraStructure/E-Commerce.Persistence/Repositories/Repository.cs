using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Context;
namespace E_Commerce.Persistence.Repositories;

public class Repository<TEntity, TKey>(ApplicationDbContext dbContext) :
    IReposirtory<TEntity, TKey>
    where TEntity : Entity<TKey>
{
    private readonly DbSet<TEntity> _dbSet =dbContext.Set<TEntity>();
    public void Add(TEntity entity)
    => dbContext.Set<TEntity>().Add(entity);

    public async Task<TEntity>?GetByIdAsync(TKey id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Set<TEntity>().FindAsync(id, cancellationToken); 
    }

    public  async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        
            return await dbContext.Set<TEntity>().ToListAsync(cancellationToken); ;
    }

    public void Remove(TEntity entity)
   => dbContext.Set<TEntity>().Remove(entity);

    public void Update(TEntity entity)
    => dbContext.Set<TEntity>().Update(entity);

    public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification ,CancellationToken cancellationToken = default)
    {
        return await _dbSet.ApplySpecification(specification).ToListAsync(cancellationToken); ;
    }

    public async Task<TEntity> GetAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.ApplySpecification(specification).FirstAsync(cancellationToken);
    }

    public async Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default)
    {
        return await _dbSet.ApplySpecification(specification).CountAsync(cancellationToken);
    }
}
