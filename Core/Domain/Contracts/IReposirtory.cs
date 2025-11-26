global using E_Commerce.Domain.Entities;
using E_Commerce.Persistence.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts;

public  interface IReposirtory<TEntity, TKey> where TEntity : Entity<TKey>
{
    Task<TEntity> GetByIdAsync(TKey id,CancellationToken cancellationToken=default);
    Task<TEntity> GetAsync(ISpecification<TEntity> specification, CancellationToken cancellationToken = default);

    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancellationToken=default);
    Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity> specification,CancellationToken cancellationToken = default);

    Task<int> CountAsync(ISpecification<TEntity> specification,CancellationToken cancellationToken=default);

}
