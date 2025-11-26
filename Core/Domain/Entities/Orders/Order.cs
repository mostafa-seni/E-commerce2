using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Orders;

public class Order : Entity<Guid>
{
    public ICollection<OrderItem> OrderItem { get; set; } = [];
    public DeliveryMethod? DeliveryMethod { get; set; }
    public int? DeliveryMethodId { get; set; }
    public decimal SubTotal { get; set; }
    public string EmailAddress { get; set; } = default!;
    public OrderAdress adress { get; set; } = default!;
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string PaymentIntentId { get; set; } = string.Empty;
}
public class OrderAdress
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? street { get; set; }
    public string? country { get; set; }
    public string? City { get; set; }
}
