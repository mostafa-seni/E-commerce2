using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts;
public interface IUnitOfWork
{
    Task<int> SaveChangesAsyc(CancellationToken cancellationToken =default);

    IReposirtory<TEntity,TKey>  GetReposirtory<TEntity, TKey>()
        where TEntity : Entity<TKey>;
}
