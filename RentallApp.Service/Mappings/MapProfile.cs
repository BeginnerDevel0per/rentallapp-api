using AutoMapper;
using RentallApp.Entity.Entites;
using RentallApp.Shared.DTOs;
using RentallApp.Shared.DTOs.CartDtos;
using RentallApp.Shared.DTOs.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Service.Mappings
{
    public class MapProfile : Profile
    {
        public MapProfile()
        {
            CreateMap<Cart, CartDto>().ReverseMap();
            CreateMap<ProductForCartDto,Product>().ReverseMap();
            CreateMap<AddCartDto, Cart>();
            CreateMap<MainCategoryDto,MainCategory>().ReverseMap();
            CreateMap<User,ProductCommentUserDto>().ReverseMap();
            CreateMap<ProductCommentDto, ProductComment>().ReverseMap();
            CreateMap<RentalDetailbyProductDto, Rental>().ReverseMap();
            CreateMap<Rental, RentalDto>().ReverseMap();
            CreateMap<ProductByUserDto, Product>().ReverseMap();
            CreateMap<ProductDto, Product>().ReverseMap();
            CreateMap<ProductImagesDto, ProductImage>().ReverseMap();
            CreateMap<SubCategoryDto, SubCategory>().ReverseMap();
            CreateMap<RegisterDto, User>();
            CreateMap<User, UserInfoDto>();
        }
    }
}
