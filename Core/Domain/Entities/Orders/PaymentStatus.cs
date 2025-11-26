using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Orders
{
    public enum PaymentStatus
    {
        Pending =0,
        Recived=1, 
        Failed=2,
    }
}
