using ContractsManager.Core.Domain.Entities;

namespace ContractsManager.Core.DTO;

public class CountryAddRequest
{
    public string? CountryName { get; set; }

    public Country ToCountry()
    {
        return new Country()
        {
            CountryName = CountryName
        };
    }
}