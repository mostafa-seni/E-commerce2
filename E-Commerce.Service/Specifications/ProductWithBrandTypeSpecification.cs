using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Specifications
{
    public class ProductWithBrandTypeSpecification : BaseSpecification<Product>
    {
        public ProductWithBrandTypeSpecification(ProductQueryParameters parameters) :
            base(CreateCeritria(parameters))
        {
            AddInclude(P => P.productType);
            AddInclude(P => P.productBrand);
            ApplyPagination(parameters.PageSize, parameters.PageIndex);
            Sort(parameters);
        }

        private void Sort(ProductQueryParameters parameters)
        {
            switch (parameters.Sort)
            {
                case ProductSortingEnum.NameAscending:
                    AddOrederBy(p => p.Name);
                    break;
                case ProductSortingEnum.NameDescending:
                    AddOrederByDesc(p => p.Name);
                    break;
                case ProductSortingEnum.PriceAscending:
                    AddOrederBy(p => p.Name);
                    break;
                case ProductSortingEnum.PriceDescending:
                    AddOrederByDesc(p => p.Name);
                    break;
                default:
                    AddOrederBy(p => p.Name);
                    break;


            }
        }

        private static Expression<Func<Product, bool>> CreateCeritria(ProductQueryParameters parameters)
        {
            return p => (!parameters.BrandId.HasValue || p.BrandId == parameters.BrandId)
             && (!parameters.TypeId.HasValue || p.TypeId == parameters.TypeId)
            &&(string.IsNullOrWhiteSpace(parameters.Search) || p.Name.Contains(parameters.Search));
        }

        public ProductWithBrandTypeSpecification(int id) :
            base(p=>p.Id == id)
        {
            AddInclude(P => P.productType);
            AddInclude(P => P.productBrand);

        }
    }
}
