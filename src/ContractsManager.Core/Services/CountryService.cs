using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Core.DTO;
using ContractsManager.Core.ServiceContracts;

namespace ContractsManager.Core.Services;

public class CountryService(ICountryRepository repository) : ICountryService
{
    private readonly ICountryRepository _repository = repository;

    public async Task<CountryResponse> AddCountry(CountryAddRequest? countryAddRequest)
    {
        ArgumentNullException.ThrowIfNull(countryAddRequest);
        ArgumentException.ThrowIfNullOrEmpty(countryAddRequest.CountryName);

        if (await _repository.GetCountryByCountryName(countryAddRequest.CountryName) != null)
        {
            throw new ArgumentException("The specified country name already exists.", nameof(countryAddRequest));
        }

        Country country = countryAddRequest.ToCountry();

        country.CountryID = Guid.NewGuid();

        await _repository.AddCountry(country);

        return country.ToCountryResponse();
    }

    public async Task<List<CountryResponse>> GetAllCountries()
    {
        List<Country> countries = await _repository.GetAllCountries();

        return [.. countries.Select(country => country.ToCountryResponse())];
    }

    public async Task<CountryResponse?> GetCountryByCountryID(Guid? id)
    {
        if (id == null) return null;

        Country? country = await _repository.GetCountryByCountryID(id);

        if (country == null) return null;

        return country.ToCountryResponse();
    }
}