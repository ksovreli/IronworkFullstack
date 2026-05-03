using AutoMapper;
using Ironwork.DTOs;
using Ironwork.Entities.Models;

public class ProductProfile : Profile
{
    public ProductProfile()
    {
        CreateMap<Product, ProductReadDto>();

        CreateMap<ProductCreateDto, Product>();
    }
}