using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IDbIntializer
    {
        Task IntializerAsync();
        Task IntialzerAuthAync();
    }
}
