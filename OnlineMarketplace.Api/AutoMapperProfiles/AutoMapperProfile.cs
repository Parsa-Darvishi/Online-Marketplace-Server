using AutoMapper;
using Microsoft.AspNetCore.Http;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Domain.DBModels;
using Model = OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Api.AutoMapperProfiles;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CityDTO, City>()
            .ReverseMap();

        CreateMap<ProvinceDTO, Province>()
            .ReverseMap();

        CreateMap<VendorDTO, Vendor>()
            .ReverseMap();

        CreateMap<TagDTO, Model.Tag>()
            .ReverseMap();

        CreateMap<ColorDTO, Color>()
            .ReverseMap();

        CreateMap<UnitDTO, Unit>()
            .ReverseMap();

        CreateMap<UserDTO, User>()
            .ReverseMap();

        CreateMap<ProductCategory, ProductCategorySimpleDTO>();

        CreateMap<ProductCategory, ProductCategoryDTO>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(x => x.Parent != null ? x.Parent.Name : null))
            .ReverseMap()
            .ForMember(d => d.Parent, opt => opt.Ignore())
            .ForMember(d => d.Children, opt => opt.Ignore());

        CreateMap<ProductCategory, ProductCategoryTreeDTO>()
            .IncludeBase<ProductCategory, ProductCategoryDTO>()
            .ForMember(d => d.Children, opt => opt.MapFrom(s => s.Children));
        CreateMap<Product, ProductDTO>()
            .ReverseMap()
            .ForMember(dest => dest.Tags, opt => opt.Ignore());

        CreateMap<ProductFeature, ProductFeatureDTO>()
            .ReverseMap();

        CreateMap<CreateNewProvinceInput, ProvinceDTO>();
        CreateMap<UpdateProvinceInput, ProvinceDTO>();

        CreateMap<CreateNewCityInput, CityDTO>();
        CreateMap<UpdateCityInput, CityDTO>();

        CreateMap<CreateNewColorInput, ColorDTO>();
        CreateMap<UpdateColorInput, ColorDTO>();

        CreateMap<CreateNewUnitInput, UnitDTO>();
        CreateMap<UpdateUnitInput, UnitDTO>();

        CreateMap<CreateNewTagInput, TagDTO>();
        CreateMap<UpdateTagInput, TagDTO>();

        CreateMap<CreateNewProductCategoryInput, ProductCategoryDTO>();
        CreateMap<UpdateProductCategoryInput, ProductCategoryDTO>();

        CreateMap<CreateNewProductInput, ProductDTO>();
        CreateMap<UpdateProductInput, ProductDTO>();

        CreateMap<CreateNewProductFeatureInput, ProductFeatureDTO>();
        CreateMap<UpdateProductFeatureInput, ProductFeatureDTO>();
    }
}
