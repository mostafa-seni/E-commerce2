using E_Commerce.Domain.Entities.Basket;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Repositories
{
    public class BasketRepository (IConnectionMultiplexer connectionMultiplexer) : 
        IBasketRepository
    {
        readonly private IDatabase _database = connectionMultiplexer.GetDatabase();

        public async Task<bool> DeleteAsync(string id)
        {
            return  await _database.KeyDeleteAsync(id);
        }

        public async Task<CustomerBasket> GetAsync(string id)
        {
            var items = await _database.StringGetAsync(id);

            if (items.IsNullOrEmpty)
                return null!;
            return (JsonSerializer.Deserialize<CustomerBasket>(items!))!;
        }

        public async Task<CustomerBasket> UpdateAsync(CustomerBasket customerBasket, TimeSpan? TTL = null)
        {
            var json = JsonSerializer.Serialize(customerBasket);
            await _database.StringSetAsync(customerBasket.Id,json ,TTL ?? TimeSpan.FromDays(7));
            return await GetAsync(customerBasket.Id);
        }
    }
}
