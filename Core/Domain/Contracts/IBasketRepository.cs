using E_Commerce.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task <bool> DeleteAsync (string id);
        Task<CustomerBasket> GetAsync (string id);
        Task<CustomerBasket> UpdateAsync (CustomerBasket customerBasket,TimeSpan? TTL = null);
    }
}
