using E_Commerce.ServiceAbstraction;
using Microsoft.EntityFrameworkCore.Storage;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using IDatabase = StackExchange.Redis.IDatabase;

namespace E_Commerce.Persistence
{
    public class CashService(IConnectionMultiplexer connectionMultiplexer) :
        ICashService
    {
        private readonly IDatabase _database= connectionMultiplexer.GetDatabase();
        public async Task<string?> GetAsync(string key)
        {
                return await _database.StringGetAsync(key);
        }

        public async Task SetAsync(string key, object value, TimeSpan TTL)
        {
            var json = JsonSerializer.Serialize(value);
           await _database.StringSetAsync(key,json,TTL);
        }
    }
}
