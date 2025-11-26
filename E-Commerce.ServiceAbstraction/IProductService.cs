using E_Commerce.Shared.common;
using E_Commerce.Shared.DataTranferObject.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServiceAbstraction;

public interface IProductService
{
    Task<Result<ProductResponse>> GetByIdAsync(int id,CancellationToken cancellationToken=default);

    Task<PaginatedResult<ProductResponse>> GetProductsAsync(ProductQueryParameters parameters,CancellationToken cancellationToken=default);

    Task<IEnumerable<BrandResponse>> GetBrandsAsync(CancellationToken cancellationtoken=default);
    Task<IEnumerable<TypeResponse>> GetTypesAsync(CancellationToken cancellationtoken = default);

}
