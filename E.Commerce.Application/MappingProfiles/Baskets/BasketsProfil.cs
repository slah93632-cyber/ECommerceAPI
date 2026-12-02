using AutoMapper;
using E.Commerce.Application.DTOs.Baskets;
using E.Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.MappingProfiles.Baskets
{
    public class BasketsProfil : Profile
    {
        public BasketsProfil()
        {
            CreateMap<CustomerBasket,BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();

        }
    }
}
