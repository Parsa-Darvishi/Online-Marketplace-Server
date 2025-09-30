using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OnlineMarketplace.Application.DTOs;
using OnlineMarketplace.Application.Inputs;
using OnlineMarketplace.Application.Interfaces;
using OnlineMarketplace.DataAccess.Interfaces;
using OnlineMarketplace.Domain.DBModels;
using OnlineMarketplace.Helpers.Errors;
using System.Text.RegularExpressions;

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
        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }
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

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx &&
        (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            var message = sqlEx.Message;
            var match = Regex.Match(message, @"with unique index '(.+?)'");

            var indexName = match.Success ? match.Groups[1].Value : "UnknownIndex";

            if (indexName.Contains("Name"))
                indexName = "Name";
            else
                indexName = "Unknown";

            throw new UniqueIndexValidationException(nameof(ProvinceDTO), indexName);
        }

        return input.Id;
    }
    public async Task<int> DeleteAsync(int id, CancellationToken ct)
    {
        var province = await provinceRepository.GetAll()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
        if (province is null)
            throw new NotFoundException(nameof(City), id);
        provinceRepository.Delete(province);

        try
        {
            await provinceRepository.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx
                                           && sqlEx.Number == 547)
        {
            throw new RestrictedDeleteException(nameof(ProvinceDTO), nameof(CityDTO));
        }

        return id;
    }
}
