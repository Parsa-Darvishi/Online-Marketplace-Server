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
        CreateMap<CityDTO, City>()
            .ReverseMap();

        CreateMap<ProvinceDTO, Province>()
            .ReverseMap();

        CreateMap<CreateNewProvinceInput, ProvinceDTO>();
        CreateMap<UpdateProvinceInput, ProvinceDTO>();

        CreateMap<CreateNewCityInput, CityDTO>();
        CreateMap<UpdateCityInput, CityDTO>();

        CreateMap<ColorDTO, Color>()
            .ReverseMap();
        CreateMap<CreateNewColorInput, ColorDTO>();
        CreateMap<UpdateColorInput, ColorDTO>();

        CreateMap<UnitDTO, Unit>()
    .ReverseMap();
        CreateMap<CreateNewUnitInput, UnitDTO>();
        CreateMap<UpdateUnitInput, UnitDTO>();

        CreateMap<TagDTO, Model.Tag>()
.ReverseMap();
        CreateMap<CreateNewTagInput, TagDTO>();
        CreateMap<UpdateTagInput, TagDTO>();

    }
}
