using ContractsManager.Core.Domain.Entities;

namespace ContractsManager.Core.DTO;

public class CountryResponse
{
    public Guid CountryID { get; set; }
    public string? CountryName { get; set; }

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (obj.GetType() != typeof(CountryResponse)) return false;

        CountryResponse compare = (CountryResponse)obj;

        return CountryID == compare.CountryID &&
        CountryName == compare.CountryName;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(CountryID, CountryName);
    }
}

public static class CountryExtensions
{
    public static CountryResponse ToCountryResponse(this Country country)
    {
        return new()
        {
            CountryID = country.CountryID,
            CountryName = country.CountryName
        };
    }
}