using E_Commerce.Domain.Entities.Basket;
using E_Commerce.Shared.DataTranferObject.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Services
{
    public class BasketService(IBasketRepository basketRepository , IMapper mapper) :
        IBasketSevice
    {
        public async Task<ICollection<BasketResponseDTO>> CreateorUpdateAsync(BasketResponseDTO basketResponse)
        {
            var basket = mapper.Map<CustomerBasket>(basketResponse);
            var update = await basketRepository.UpdateAsync(basket);
            return (ICollection<BasketResponseDTO>)mapper.Map<BasketResponseDTO>(update);

        }

        public  Task DeleteAsync(string id)
        {
            return  basketRepository.DeleteAsync(id);
        }

        public async Task<ICollection<BasketResponseDTO>> GetByIDAsync(string id)
        {
            var basket = await basketRepository.GetAsync(id);   
            return (ICollection<BasketResponseDTO>)mapper.Map<BasketResponseDTO>(basket);
        }
    }
}
