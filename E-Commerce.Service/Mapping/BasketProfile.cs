using E_Commerce.Domain.Entities.Basket;
using E_Commerce.Shared.DataTranferObject.Basket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Mapping
{
    public class BasketProfile :Profile
    {
        public BasketProfile()
        {
            CreateMap<BasketItem,BasketProducts>().
                ReverseMap();

            CreateMap<CustomerBasket,BasketResponseDTO>().
                ReverseMap();
        }


    }
}
