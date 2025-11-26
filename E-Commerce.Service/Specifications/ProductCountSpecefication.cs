using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Specifications
{
    public sealed class ProductCountSpecefication(ProductQueryParameters parameters) : BaseSpecification<Product>(CreateCeritria(parameters))
    {
        private static Expression<Func<Product, bool>> CreateCeritria(ProductQueryParameters parameters)
        {
            return p => (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId)
             && (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId)
            && (string.IsNullOrWhiteSpace(parameters.Search) || p.Name.Contains(parameters.Search));
        }
    }
}
