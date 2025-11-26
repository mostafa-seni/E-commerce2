namespace E_Commerce.Persistence.Repositories;

public static class SpecificationEvaluator 
{
    public static IQueryable<TEntity> ApplySpecification<TEntity>(this IQueryable<TEntity> IncludeInput, ISpecification<TEntity> specification)
        where TEntity : class
    {
        var query = IncludeInput;
        if (specification.Criteria != null) 
            query = query.Where(specification.Criteria);
        

        foreach (var include in specification.includes)
          query =  query.Include(include);

        if(specification.OrderBy != null)
            query = query.OrderBy(specification.OrderBy);
        else if(specification.OrderByDesc!=null)
            query = query.OrderByDescending(specification.OrderByDesc);

        if (specification.IsPaginated)
        {
            query = query.Skip(specification.Skip)
                .Take(specification.Take);

        }
        return query;
        
    }
}