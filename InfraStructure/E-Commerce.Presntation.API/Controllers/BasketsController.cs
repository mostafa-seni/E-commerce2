using E_Commerce.ServiceAbstraction;
using E_Commerce.Shared.DataTranferObject.Basket;
using Microsoft.AspNetCore.Mvc;
namespace E_Commerce.Presntation.API.Controllers;

public class BasketsController(IBasketSevice basketSevice) :
    ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<BasketResponseDTO>> Update(BasketResponseDTO basketResponse)
    {
        return Ok(await basketSevice.CreateorUpdateAsync(basketResponse));
    } 
    [HttpGet]
    public async Task<ActionResult<BasketResponseDTO>> GetById(string id)
    {
        return Ok(await basketSevice.GetByIDAsync(id));
    }
    [HttpDelete]
    public async Task<ActionResult> DeleteAsync(string id)
    {
        await basketSevice.DeleteAsync(id);
        return NoContent();
    }
}
