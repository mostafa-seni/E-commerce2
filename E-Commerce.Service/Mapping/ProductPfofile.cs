using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Service.Mapping;

internal class ProductPfofile : Profile
{
    public ProductPfofile()
    {
        CreateMap<Product, ProductResponse>()
            .ForMember(d => d.productBrand
            , o => o.MapFrom(s => s.productBrand.Name))
            .ForMember(d => d.ProductType
            , o => o.MapFrom(s => s.productType.Name))
            .ForMember(d => d.PictureUrl
            , o => o.MapFrom<ProductPictureUrlResolver>());
        CreateMap<ProductBrand, BrandResponse>();
        CreateMap<ProductType, TypeResponse>();
    }

}
internal class ProductPictureUrlResolver(IConfiguration configuration) :
    IValueResolver<Product, ProductResponse, string>
{
    public string Resolve(Product source, ProductResponse destination, string destMember, ResolutionContext context)
    {
        if (!string.IsNullOrEmpty(source.PictureUrl))
            return configuration["BaseUrl"] +source.PictureUrl;
        return string.Empty;
        
    }
}
