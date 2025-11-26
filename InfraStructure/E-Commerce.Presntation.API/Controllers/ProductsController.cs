using E_Commerce.Presntation.API.Attributes;
using E_Commerce.ServiceAbstraction;
using E_Commerce.Shared.DataTranferObject.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace E_Commerce.Presntation.API.Controllers;
public class ProductsController(IProductService service) : ApiControllerBase
{
    //GetProducts
    [RedisCash(5)]
    [HttpGet]
    public async Task<ActionResult<PaginatedResult<ProductResponse>>> GetProducts([FromQuery]ProductQueryParameters parameters,CancellationToken cancellationToken)
    {
        var response = await service.GetProductsAsync(parameters,cancellationToken);
        return Ok(response);
    }

    //GetById
    [Authorize]
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id,CancellationToken cancellationToken =default)
    {
        var response = await service.GetByIdAsync(id,cancellationToken);
        return HandelResult(response);
    }

    //GetBrands
    [HttpGet("Brands")]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetBrands(CancellationToken cancellationToken)
    {
        var response = await service.GetBrandsAsync(cancellationToken);
        return Ok(response);
    }

    [HttpGet ("Types")]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetTypes(CancellationToken cancellationToken)
    {
        var response = await service.GetTypesAsync(cancellationToken);
        return Ok(response);
    }
}
