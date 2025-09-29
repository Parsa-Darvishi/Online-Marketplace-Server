using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;

namespace OnlineMarketplace.Application.Services;


public class CityService(
    IGenericRepository<City> cityRepository,
    IMapper mapper
    ) : ICityService
{
    public async Task AddAsync(CreateNewCityInput input, CancellationToken ct)
    {
        var dto = mapper.Map<CityDTO>(input);
        var entity = mapper.Map<City>(dto);
        await cityRepository.AddAsync(entity, ct);
        await cityRepository.SaveChangesAsync(ct);
    }

    public IQueryable<CityDTO> GetAll()
        => cityRepository.GetAll<CityDTO>();

    public IQueryable<CityDTO> GetById(int id)
        => cityRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<CityDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateCityInput input, CancellationToken ct)
    {
        var entity = await cityRepository.GetAll()
            .Where(x => x.Id == input.Id)
            .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(City), input.Id);

        var dto = mapper.Map<CityDTO>(input);
        entity = mapper.Map<City>(dto);
        cityRepository.Update(entity);
        await cityRepository.SaveChangesAsync(ct);

        return input.Id;
    }
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var city = cityRepository.GetAll().Where(x => x.Id == id).FirstOrDefault();
        if (city is null)
            throw new NotFoundException(nameof(City), id);
        cityRepository.Delete(city);
        await cityRepository.SaveChangesAsync(ct);
        return id;
    }

}
