using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositories
{
    public class UnitOfWork(ApplicationDbContext dbContext) :
        IUnitOfWork
    {
        private readonly Dictionary<string, object> _repositories = [];
        public IReposirtory<TEntity, TKey> GetReposirtory<TEntity, TKey>() where TEntity : Entity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (_repositories.TryGetValue(typeName, out object? Value))
                return (Value as IReposirtory<TEntity, TKey>)!;
            var repo = new Repository<TEntity,TKey>(dbContext);
            return repo;
        }

        public async Task<int> SaveChangesAsyc(CancellationToken cancellationToken = default)
        {
           return await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
