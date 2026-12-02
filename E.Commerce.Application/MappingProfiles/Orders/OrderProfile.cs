using AutoMapper;
using E.Commerce.Application.DTOs.Orders;
using E.Commerce.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Application.MappingProfiles.Orders
{
    public class OrderProfile : Profile
    {
        public OrderProfile() 
        {
            CreateMap<OrderAddressDto,OrderAddress>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>()
                .ForMember(D => D.DeliveryMethod, opt => opt.MapFrom(S => S.DeliveryMethod.ShortName))
                .ForMember(D => D.DeliveryMethod, opt => opt.MapFrom(S => S.DeliveryMethod.Cost))
                .ForMember(D => D.Status, opt => opt.MapFrom(S => S.Status.ToString()))
                .ForMember(D => D.Totle, opt => opt.MapFrom(S => S.GetTotle()))
                ;
                
            CreateMap<OrderItem, OrderItemDto>()
               .ForMember(D => D.ProductId, opt => opt.MapFrom(S => S.Product.ProductId))
               .ForMember(D => D.ProductName, opt => opt.MapFrom(S => S.Product.ProductName))
               .ForMember(D => D.PictureUrl, opt => opt.MapFrom(S => S.Product.PictureUrl))
                ;

        }
    }
}
