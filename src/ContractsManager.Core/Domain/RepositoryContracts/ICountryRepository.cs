using ContractsManager.Core.Domain.Entities;

namespace ContractsManager.Core.Domain.RepositoryContracts;

public interface ICountryRepository
{
    Task<Country> AddCountry(Country country);
    Task<List<Country>> GetAllCountries();
    Task<Country?> GetCountryByCountryID(Guid? countryID);
    Task<Country?> GetCountryByCountryName(string countryName);
}
