using AutoMapper;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Domain.DBModels;
using Model = OnlineMarketplace.Domain.DBModels;

namespace OnlineMarketplace.Api.AutoMapperProfiles;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<CityDTO, City>().ReverseMap();
        CreateMap<ProvinceDTO, Province>().ReverseMap();
        CreateMap<VendorDTO, Vendor>().ReverseMap();
        CreateMap<TagDTO, Model.Tag>().ReverseMap();
        CreateMap<ColorDTO, Color>().ReverseMap();

        CreateMap<UnitDTO, Unit>()
            .ForMember(dest => dest.Products, opt => opt.Ignore())
            .ReverseMap();

        CreateMap<UserDTO, User>().ReverseMap();


        CreateMap<ProductCategory, ProductCategorySimpleDTO>();

        CreateMap<ProductCategory, ProductCategoryDTO>()
            .ForMember(dest => dest.ParentName, opt => opt.MapFrom(x => x.Parent != null ? x.Parent.Name : null))
            .ReverseMap()
            .ForMember(d => d.Parent, opt => opt.Ignore())
            .ForMember(d => d.Children, opt => opt.Ignore());

        CreateMap<ProductCategory, ProductCategoryTreeDTO>()
            .IncludeBase<ProductCategory, ProductCategoryDTO>()
            .ForMember(d => d.Children, opt => opt.Ignore());

        CreateMap<CreateNewProductCategoryInput, ProductCategoryDTO>();
        CreateMap<UpdateProductCategoryInput, ProductCategoryDTO>();

        CreateMap<Feature, FeatureDTO>().ReverseMap();
        CreateMap<CreateNewFeatureInput, FeatureDTO>().ReverseMap();
        CreateMap<UpdateFeatureInput, FeatureDTO>().ReverseMap();

        CreateMap<ProductFeature, ProductFeatureDTO>().ReverseMap();

        CreateMap<ProductFeatureDTO, ProductFeature>()
            .ForMember(dest => dest.Product, opt => opt.Ignore())
            .ForMember(dest => dest.Feature, opt => opt.Ignore());

        CreateMap<CreateNewProductFeatureInput, ProductFeatureDTO>();
        CreateMap<UpdateProductFeatureInput, ProductFeatureDTO>();
        CreateMap<ProductFeatureInput, ProductFeatureDTO>();

        CreateMap<Product, ProductDTO>()
            .ForMember(dest => dest.Features, opt => opt.MapFrom(src => src.ProductFeatures));

        CreateMap<ProductDTO, Product>()
            .ForMember(dest => dest.ProductFeatures, opt => opt.MapFrom(src => src.Features));

        CreateMap<CreateNewProductInput, ProductDTO>();
        CreateMap<UpdateProductInput, ProductDTO>();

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

    }
}
