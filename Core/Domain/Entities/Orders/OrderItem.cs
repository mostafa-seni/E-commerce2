using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Orders
{
    public class OrderItem :Entity<Guid>
    {
        public int ProductId { get; init; }
        public string Name { get; init; }
        public decimal Price { get; init; }
        public string PictureUrl { get; init; }
        public int Quantity { get; init; }
        public Guid OrderID { get; set; }
    }
}
