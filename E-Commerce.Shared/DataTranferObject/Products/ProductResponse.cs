using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DataTranferObject.Products;

public record ProductResponse 
{
    public int Id { get; init; }
    public string Name { get; init; }
    public string Description { get; init; }
    public decimal Price { get; init; }
    public string PictureUrl { get; init; }
    public string productBrand { get; init; }
    public string ProductType { get; init; }
}  
   

