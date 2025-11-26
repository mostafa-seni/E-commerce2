using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DataTranferObject.Products
{
    public class ProductQueryParameters
    {
        private const int MAXPAGESIZE= 10;
        private const int DEFUALTPAGESIZE=5;
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? Search { get; set; }
        public ProductSortingEnum? Sort { get; set; }
        public int PageIndex { get; set; } = 1;
        private int pagesize { get; set; } = DEFUALTPAGESIZE;
        public int PageSize 
        { get => pagesize;
            set => pagesize = value > MAXPAGESIZE ? MAXPAGESIZE
            : value < DEFUALTPAGESIZE ? DEFUALTPAGESIZE : value;
        }
    }
    public enum ProductSortingEnum { 
        NameAscending =1, 
        NameDescending = 2,
        PriceAscending = 3,
        PriceDescending = 4
    }
}
