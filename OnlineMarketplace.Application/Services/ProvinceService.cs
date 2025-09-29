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

public class ProvinceService(
    IGenericRepository<Province> provinceRepository,
    IMapper mapper) : IProvinceService
{
    public async Task AddAsync(CreateNewProvinceInput input, CancellationToken ct)
    {
        var dto = mapper.Map<ProvinceDTO>(input);
        var entity = mapper.Map<Province>(dto);
        await provinceRepository.AddAsync(entity, ct);
        await provinceRepository.SaveChangesAsync(ct);
    }


    public IQueryable<ProvinceDTO> GetAll()
        => provinceRepository.GetAll<ProvinceDTO>();

    public IQueryable<ProvinceDTO> GetById(int id)
        => provinceRepository.GetAll()
        .Where(x => x.Id == id)
        .ProjectTo<ProvinceDTO>(mapper.ConfigurationProvider);

    public async Task<int> UpdateAsync(UpdateProvinceInput input, CancellationToken ct)
    {
        var entity = await provinceRepository.GetAll()
                    .Where(x => x.Id == input.Id)
                    .FirstOrDefaultAsync(ct);

        if (entity is null)
            throw new NotFoundException(nameof(City), input.Id);

        var dto = mapper.Map<ProvinceDTO>(input);
        entity = mapper.Map<Province>(dto);
        provinceRepository.Update(entity);
        await provinceRepository.SaveChangesAsync(ct);

        return input.Id;
    }
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var province = await provinceRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (province is null)
            throw new NotFoundException(nameof(City), id);
        provinceRepository.Delete(province);
        await provinceRepository.SaveChangesAsync(ct);
        return id;
    }
}
