using AutoMapper;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Domain.DBModels;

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

    }
}
