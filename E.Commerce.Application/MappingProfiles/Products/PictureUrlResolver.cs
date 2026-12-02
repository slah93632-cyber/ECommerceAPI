using AutoMapper;
using E.Commerce.Application.DTOs.Products;
using E.Commerce.Domain.Entities.Products;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.MappingProfiles.Products
{
    public class PictureUrlResolver (IConfiguration configuration): IValueResolver<Product, ProductDto, string>
    {
        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            return $"{configuration["BaseUrl"]}/{source.PictureUrl}";
        }
    }
}
