using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Enums;

namespace ContractsManager.Core.DTO;

public class PersonResponse
{
    public Guid PersonID { get; set; }
    public string? PersonName { get; set; }
    public string? Email { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Gender { get; set; }
    public Guid? CountryID { get; set; }
    public string? Address { get; set; }
    public bool ReceiveNewsLetters { get; set; }
    public int? Age { get; set; }
    public string? Country { get; set; }

    public PersonUpdateRequest ToPersonUpdateRequest()
    {
        return new()
        {
            PersonID = PersonID,
            PersonName = PersonName,
            Email = Email,
            DateOfBirth = DateOfBirth,
            Gender = Enum.Parse<GenderOptions>(Gender ?? GenderOptions.Other.ToString(), true),
            CountryID = CountryID,
            Address = Address,
            ReceiveNewsLetters = ReceiveNewsLetters
        };
    }

    public override bool Equals(object? obj)
    {
        if (obj == null) return false;
        if (obj.GetType() != typeof(PersonResponse)) return false;

        PersonResponse compare = (PersonResponse)obj;

        return PersonID == compare.PersonID &&
               PersonName == compare.PersonName &&
               Email == compare.Email &&
               DateOfBirth == compare.DateOfBirth &&
               Gender == compare.Gender &&
               CountryID == compare.CountryID &&
               Address == compare.Address &&
               ReceiveNewsLetters == compare.ReceiveNewsLetters &&
               Age == compare.Age &&
               Country == compare.Country;
    }

    public override int GetHashCode()
    {
        HashCode hash = new();

        hash.Add(PersonID);
        hash.Add(PersonName);
        hash.Add(Email);
        hash.Add(DateOfBirth);
        hash.Add(Gender);
        hash.Add(CountryID);
        hash.Add(Address);
        hash.Add(ReceiveNewsLetters);
        hash.Add(Age);
        hash.Add(Country);

        return hash.ToHashCode();
    }

    public override string ToString()
    {
        return $"Person ID: {PersonID}, Person Name: {PersonName}, Email: {Email}, " +
               $"Date of Birth: {DateOfBirth?.ToString("yyyy-MM-dd")}, Gender: {Gender}, " +
               $"Country ID: {CountryID}, Country: {Country}, Address: {Address}, " +
               $"Receive News Letters: {ReceiveNewsLetters}, Age: {Age}";
    }
}

public static class PersonExtensions
{
    public static PersonResponse ToPersonResponse(this Person person)
    {
        int? age = null;

        if (person.DateOfBirth != null)
        {
            double ageCalculation = (DateTime.Now - person.DateOfBirth.Value).TotalDays / 365.25;
            age = (int)Math.Round(ageCalculation, 0);
        }

        return new()
        {
            PersonID = person.PersonID,
            PersonName = person.PersonName,
            Email = person.Email,
            DateOfBirth = person.DateOfBirth,
            Gender = person.Gender,
            CountryID = person.CountryID,
            Address = person.Address,
            ReceiveNewsLetters = person.ReceiveNewsLetters,
            Age = age,
            Country = person.Country?.CountryName
        };
    }
}