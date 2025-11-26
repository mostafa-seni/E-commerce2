using E_Commerce.Domain.Entities;
using System.Linq.Expressions;

namespace E_Commerce.Persistence.Repositories;

public interface ISpecification<TEntity> 
    where TEntity : class
{
    Expression<Func<TEntity, bool>> Criteria { get; }
    ICollection<Expression<Func<TEntity,object>>> includes { get; }
    Expression<Func<TEntity, object>> OrderBy { get; }
    Expression<Func<TEntity, object>> OrderByDesc { get; }
    int Skip { get; }
    int Take { get; }
    bool IsPaginated { get; }

}