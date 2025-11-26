global using E_Commerce.Domain.Entities.Orders;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Context.Configrations
{
    internal class OrderItemconfegration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.OwnsOne(i => i.ProductId, static o => o.WithOwner());
            builder.Property(o => o.Price)
                .HasColumnType("decimal(10,2)");
        }
    }
}
