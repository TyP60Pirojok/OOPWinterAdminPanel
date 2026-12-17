using AutoMapper;
using Data;
using Services.DTOs;

namespace Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ProductDto>();
            CreateMap<ProductDto, Product>().ForMember(d => d.Id, opt => opt.Ignore());
            CreateMap<User, UserResponseDto>();
        }
    }
}