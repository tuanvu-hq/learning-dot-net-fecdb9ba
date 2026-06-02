using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContractsManager.Infrastructure.Repositories;

public class CountryRepository(ApplicationDbContext db) : ICountryRepository
{
    private readonly ApplicationDbContext _db = db;

    public async Task<Country> AddCountry(Country country)
    {
        await _db.Countries.AddAsync(country);
        await _db.SaveChangesAsync();

        return country;
    }

    public async Task<List<Country>> GetAllCountries()
    {
        return await _db.Countries.ToListAsync();
    }

    public async Task<Country?> GetCountryByCountryID(Guid? countryID)
    {
        return await _db.Countries.FirstOrDefaultAsync(temp => temp.CountryID == countryID);
    }

    public async Task<Country?> GetCountryByCountryName(string countryName)
    {
        return await _db.Countries.FirstOrDefaultAsync(temp => temp.CountryName == countryName);
    }
}
