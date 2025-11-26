using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Shared.DataTranferObject.Products;

public record TypeResponse 
{
    public int Id { get; init; }
    public string Name { get; init; }
} 

