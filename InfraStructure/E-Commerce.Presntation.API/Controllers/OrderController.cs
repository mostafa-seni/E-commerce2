using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Presntation.API.Controllers
{
    [Authorize]
    public class OrderController :ApiControllerBase
    {
        //Create(basketid , address , Delivery Method Id)
        //Get all ()
        //GetById
        //GetAllDeliveryMethod
    }
}
