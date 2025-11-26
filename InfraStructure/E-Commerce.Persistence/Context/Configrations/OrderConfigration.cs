global using Order = E_Commerce.Domain.Entities.Orders.Order;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Persistence.Context.Configrations
{
    internal class OrderConfigration 
        : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(x => x.OrderItem)
                .WithOne()
                .HasForeignKey(x=>x.OrderID)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(o => o.DeliveryMethod)
                .WithMany()
                .HasForeignKey(O => O.DeliveryMethodId);
            builder.OwnsOne(x => x.adress, o => o.WithOwner());

            builder.HasIndex(x => x.EmailAddress);
            builder.Property(x => x.SubTotal)
                .HasColumnType("decimal(10,2)");
            builder.Property(x => x.Status)
                .HasConversion<string>();
            builder.Property(x => x.EmailAddress)
                .HasColumnType("varChar")
                .HasMaxLength(128); 
            builder.Property(x => x.PaymentIntentId)
                .HasColumnType("varChar")
                .HasMaxLength(128);

        }
    }
}
