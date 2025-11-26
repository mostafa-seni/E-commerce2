

using E_Commerce.Service.Exeptions;
using E_Commerce.Service.Specifications;
using E_Commerce.Shared.common;
using System.Threading;

namespace E_Commerce.Service.Services
{
    internal class ProductService(IUnitOfWork unitOfWork , IMapper mapper) :
        IProductService
    {
        public async Task<IEnumerable<BrandResponse>> GetBrandsAsync(CancellationToken cancellationtoken = default)
        {
            var brands =  await unitOfWork.GetReposirtory<ProductBrand, int>()
                .GetAllAsync(cancellationtoken);

            return mapper.Map<IEnumerable<BrandResponse>>(brands);
        }

        public async Task<Result<ProductResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var brands = await unitOfWork.GetReposirtory<Product, int>()
                            .GetAsync(new ProductWithBrandTypeSpecification(id),cancellationToken);
            if (brands == null)
                Error.NotFound();
            return mapper.Map<ProductResponse>(brands);
        }

        public async Task<PaginatedResult<ProductResponse>> GetProductsAsync(ProductQueryParameters parameters,CancellationToken cancellationToken = default)
        {
            var spec = new ProductWithBrandTypeSpecification(parameters);
            var products = await unitOfWork.GetReposirtory<Product, int>()
                            .GetAllAsync(spec,cancellationToken);

            var TotalCount = await unitOfWork.GetReposirtory<Product, int>()
                            .CountAsync(new ProductCountSpecefication(parameters),cancellationToken);


            var product = mapper.Map<IEnumerable<ProductResponse>>(products);
            return new(parameters.PageIndex,product.Count(), TotalCount, product);
        }

        public async Task<IEnumerable<TypeResponse>> GetTypesAsync(CancellationToken cancellationtoken = default)
        {
            var types = await unitOfWork.GetReposirtory<ProductType, int>()
                            .GetAllAsync(cancellationtoken);

            return mapper.Map<IEnumerable<TypeResponse>>(types);
        }
    }
}
