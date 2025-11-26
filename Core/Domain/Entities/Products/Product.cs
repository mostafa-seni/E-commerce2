using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Entities.Products;

public class Product : Entity<int>

{
    public string? Name { get; set; }
    public string Description { get; set; }
    public string? PictureUrl { get; set; }
    public decimal Price { get; set; }
    public ProductBrand productBrand { get; set; }

    public int BrandId { get; set; }
    public ProductType productType { get; set; }

    public int TypeId { get; set; }
}
