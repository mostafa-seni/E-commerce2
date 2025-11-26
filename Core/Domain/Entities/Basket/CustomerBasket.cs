using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Basket;

public class CustomerBasket
{
    #nullable disable
    public string Id { get; set; }
    public ICollection<BasketItem> basketproducts { get; set; }
}
