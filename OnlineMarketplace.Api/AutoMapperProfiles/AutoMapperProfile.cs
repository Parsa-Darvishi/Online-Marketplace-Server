using AutoMapper;
using OnlineMarketplace.Application.DTOs;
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
    }
}
