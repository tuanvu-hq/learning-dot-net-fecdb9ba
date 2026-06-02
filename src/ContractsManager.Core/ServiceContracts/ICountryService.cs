using ContractsManager.Core.DTO;

namespace ContractsManager.Core.ServiceContracts;

public interface ICountryService
{
    Task<CountryResponse> AddCountry(CountryAddRequest? request);
    Task<List<CountryResponse>> GetAllCountries();
    Task<CountryResponse?> GetCountryByCountryID(Guid? id);
}
