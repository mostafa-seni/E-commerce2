using E_Commerce.Shared.DataTranferObject.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ServiceAbstraction;

public interface IBasketSevice
{
    Task<ICollection<BasketResponseDTO>> CreateorUpdateAsync(BasketResponseDTO basketResponse);
    Task<ICollection<BasketResponseDTO>> GetByIDAsync(string id);
    Task DeleteAsync(string id);
}
