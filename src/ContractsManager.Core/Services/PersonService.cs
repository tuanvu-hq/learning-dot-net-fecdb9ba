using ContractsManager.Core.Exceptions;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;
using ContractsManager.Core.Helpers;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using System.Linq.Expressions;

namespace ContractsManager.Core.Services;

public class PersonService(ICountryRepository countryRepository, IPersonRepository personRepository) : IPersonService
{
    private readonly ICountryRepository _countryRepository = countryRepository;
    private readonly IPersonRepository _personRepository = personRepository;


    public async Task<PersonResponse> AddPerson(PersonAddRequest? request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidationHelper.ModelValidation(request);
        PersonHelper.ThrowIfDuplicateName(request.PersonName, await _personRepository.GetAllPeople());

        Person person = request.ToPerson();
        PersonResponse personResponse = person.ToPersonResponse();

        await _personRepository.AddPerson(person);

        return personResponse;
    }

    public async Task<List<PersonResponse>> GetAllPeople()
    {
        List<Person> people = await _personRepository.GetAllPeople();

        return [.. people.Select(person => person.ToPersonResponse())];
    }


    public async Task<PersonResponse?> GetPersonByPersonID(Guid? id)
    {
        if (id == null) return null;

        Person? person = await _personRepository.GetPersonByPersonID(id);

        if (person == null) return null;

        return person.ToPersonResponse();
    }

    public async Task<List<PersonResponse>> GetFilteredPeople(string searchBy, string? searchString)
    {
        if (string.IsNullOrEmpty(searchString))
        {
            List<Person> allPeople = await _personRepository.GetAllPeople();

            return [.. allPeople.Select(person => person.ToPersonResponse())];
        }

        Expression<Func<Person, bool>> expression = searchBy switch
        {
            nameof(PersonResponse.PersonName) => p => p.PersonName != null && p.PersonName.Contains(searchString, StringComparison.OrdinalIgnoreCase),
            nameof(PersonResponse.Email) => p => p.Email != null && p.Email.Contains(searchString, StringComparison.OrdinalIgnoreCase),
            nameof(PersonResponse.Gender) => p => p.Gender != null && p.Gender.Contains(searchString, StringComparison.OrdinalIgnoreCase),
            nameof(PersonResponse.Address) => p => p.Address != null && p.Address.Contains(searchString, StringComparison.OrdinalIgnoreCase),
            nameof(PersonResponse.CountryID) => p => p.CountryID != null && p.CountryID.Value.ToString().Contains(searchString, StringComparison.OrdinalIgnoreCase),
            nameof(PersonResponse.DateOfBirth) => p => p.DateOfBirth != null && p.DateOfBirth.Value.ToString().Contains(searchString, StringComparison.OrdinalIgnoreCase),
            _ => p => true
        };

        List<Person> filteredPeople = await _personRepository.GetFilteredPeople(expression);

        return filteredPeople.Select(person => person.ToPersonResponse()).ToList();
    }

    public async Task<List<PersonResponse>> GetSortedPeople(List<PersonResponse> personResponses, string sortBy, SortOrderOptions sortOrder)
    {
        if (string.IsNullOrEmpty(sortBy)) return personResponses;

        Func<PersonResponse, object?> keySelector = sortBy switch
        {
            nameof(PersonResponse.PersonName) => p => p.PersonName,
            nameof(PersonResponse.Email) => p => p.Email,
            nameof(PersonResponse.DateOfBirth) => p => p.DateOfBirth,
            nameof(PersonResponse.Age) => p => p.Age,
            nameof(PersonResponse.Country) => p => p.Country,
            nameof(PersonResponse.Address) => p => p.Address,
            nameof(PersonResponse.ReceiveNewsLetters) => p => p.ReceiveNewsLetters,
            _ => p => p.PersonName
        };

        var sorted = sortOrder == SortOrderOptions.ASC
            ? personResponses.OrderBy(keySelector)
            : personResponses.OrderByDescending(keySelector);

        return [.. sorted];
    }

    public async Task<PersonResponse> UpdatePerson(PersonUpdateRequest? request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ValidationHelper.ModelValidation(request);

        Person? person = await _personRepository.GetPersonByPersonID(request.PersonID);

        ArgumentNullException.ThrowIfNull(person);

        if (person == null) throw new InvalidPersonIdException("Given Person ID is invalid");

        person.PersonID = request.PersonID;
        person.PersonName = request.PersonName;
        person.Email = request.Email;
        person.DateOfBirth = request.DateOfBirth;
        person.Gender = request.Gender.ToString();
        person.CountryID = request.CountryID;
        person.Address = request.Address;
        person.ReceiveNewsLetters = request.ReceiveNewsLetters;

        await _personRepository.UpdatePerson(person);

        return person.ToPersonResponse();
    }

    public async Task<bool> DeletePerson(Guid? id)
    {
        if (!id.HasValue) throw new ArgumentNullException(nameof(id));

        Person? person = await _personRepository.GetPersonByPersonID(id);

        if (person == null) return false;

        await _personRepository.DeletePersonByPersonID(id);

        return true;
    }
}
