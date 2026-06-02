using AutoFixture;
using FluentAssertions;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.Core.Services;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using Moq;
using System.Linq.Expressions;

namespace ContractsManager.ServiceTest;

public class PersonServiceTest
{
    private readonly ICountryService _countryService;
    private readonly IPersonService _personService;
    private readonly Mock<ICountryRepository> _countryMock;
    private readonly Mock<IPersonRepository> _personMock;
    private readonly Fixture _fixture;
    private readonly List<Country> _countries = [];
    private readonly List<Person> _people = [];


    public PersonServiceTest()
    {
        _countryMock = new Mock<ICountryRepository>(MockBehavior.Strict);
        _personMock = new Mock<IPersonRepository>(MockBehavior.Strict);
        _countryService = new CountryService(_countryMock.Object);
        _personService = new PersonService(_countryMock.Object, _personMock.Object);
        _fixture = new Fixture();
    }

    #region Mock

    private static void MockAddCountry(Mock<ICountryRepository> mock, List<Country> list)
    {
        mock
            .Setup(r => r.AddCountry(It.IsAny<Country>()))
            .ReturnsAsync((Country country) =>
            {
                list.Add(country);

                return country;
            });
    }

    private static void MockGetCountryByCountryName(Mock<ICountryRepository> mock, List<Country> list)
    {
        mock
            .Setup(r => r.GetCountryByCountryName(It.IsAny<string>()))
            .ReturnsAsync((string name) => list.FirstOrDefault(c => c.CountryName == name));
    }

    private static void MockAddPerson(Mock<IPersonRepository> mock, List<Person> list)
    {
        mock
            .Setup(r => r.AddPerson(It.IsAny<Person>()))
            .ReturnsAsync((Person person) =>
            {
                list.Add(person);

                return person;
            });
    }

    private static void MockGetAllPeople(Mock<IPersonRepository> mock, List<Person> list)
    {
        mock
            .Setup(r => r.GetAllPeople())
            .ReturnsAsync(() => list);
    }

    private static void MockGetFilteredPeople(Mock<IPersonRepository> mock, List<Person> list)
    {
        mock
            .Setup(r => r.GetFilteredPeople(It.IsAny<Expression<Func<Person, bool>>>()))
            .ReturnsAsync((Expression<Func<Person, bool>> expression) => [.. list.Where(expression.Compile())]);
    }

    private static void MockGetPersonByPersonID(Mock<IPersonRepository> mock, List<Person> list)
    {
        mock
            .Setup(r => r.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync((Guid? id) =>
            {
                return list.FirstOrDefault(p => p.PersonID == id);
            });
    }

    private static void MockDeletePersonByPersonID(Mock<IPersonRepository> mock, List<Person> list)
    {
        mock
            .Setup(r => r.DeletePersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync((Guid? id) =>
            {
                int removed = list.RemoveAll(p => p.PersonID == id);

                return removed > 0;
            });
    }

    #endregion

    #region Fixture

    private CountryAddRequest GetCountryAddRequestFixture()
    {
        return _fixture.Create<CountryAddRequest>();
    }

    private PersonAddRequest GetPersonAddRequestFixture()
    {
        return _fixture
        .Build<PersonAddRequest>()
        .With(temp => temp.PersonName, string.Concat(_fixture.Create<string>().Where(char.IsLetter)) + " Smith")
        .With(temp => temp.Email, $"{_fixture.Create<string>()[..5]}@email.com")
        .With(temp => temp.DateOfBirth, DateTime.Today.AddYears(-30))
        .Create();
    }

    #endregion

    #region AddPerson

    [Fact]
    public async Task AddPerson_ShouldThrowIsNull()
    {
        PersonAddRequest? request = null;

        Func<Task> action = async () => await _personService.AddPerson(request);

        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task AddPerson_PersonName_ShouldThrowIsNull()
    {
        PersonAddRequest? personAddRequest = _fixture
        .Build<PersonAddRequest>()
        .With(temp => temp.PersonName, null as string)
        .Create();

        Func<Task> action = async () => await _personService.AddPerson(personAddRequest);

        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task AddPerson_Ok()
    {
        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        PersonAddRequest request = GetPersonAddRequestFixture();

        PersonResponse response = await _personService.AddPerson(request);
        List<PersonResponse> list = await _personService.GetAllPeople();

        response.PersonID.Should().NotBeEmpty();

        list.Should().Contain(response);

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region GetAllPeople

    [Fact]
    public async Task GetAllPeople_ShouldReturnEmptyList()
    {
        MockGetAllPeople(_personMock, []);

        List<PersonResponse> list = await _personService.GetAllPeople();

        list.Should().BeEmpty();

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }


    [Fact]
    public async Task GetAllPeople_Ok()
    {
        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        List<PersonAddRequest> list =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];

        List<PersonResponse> expectedList = [];

        foreach (PersonAddRequest request in list)
        {
            expectedList.Add(await _personService.AddPerson(request));
        }

        List<PersonResponse> actualList = await _personService.GetAllPeople();

        actualList.Should().BeEquivalentTo(expectedList);

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region GetPersonByPersonID

    [Fact]
    public async Task GetPersonByPersonID_ShouldReturnIsNull()
    {
        Guid? id = null;

        PersonResponse? response = await _personService.GetPersonByPersonID(id);

        response.Should().BeNull();
    }

    [Fact]
    public async Task GetPersonByPersonID_Ok()
    {
        MockAddCountry(_countryMock, _countries);
        MockGetCountryByCountryName(_countryMock, _countries);

        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);
        MockGetPersonByPersonID(_personMock, _people);

        CountryAddRequest countryRequest = GetCountryAddRequestFixture();
        PersonAddRequest personRequest = GetPersonAddRequestFixture();

        await _countryService.AddCountry(countryRequest);

        PersonResponse personResponse = await _personService.AddPerson(personRequest);
        PersonResponse? personResponseViaID = await _personService.GetPersonByPersonID(personResponse.PersonID);

        personResponse.Should().Be(personResponseViaID);

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    #endregion

    #region GetFilteredPeople

    [Fact]
    public async Task GetFilteredPeople_EmptySearchText_ShouldReturnUnfilteredList()
    {
        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        List<PersonAddRequest> list =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];
        List<PersonResponse> expectedList = [];

        foreach (PersonAddRequest request in list)
        {
            expectedList.Add(await _personService.AddPerson(request));
        }

        List<PersonResponse> personList = await _personService.GetFilteredPeople(nameof(Person.PersonName), "");

        personList.Should().Contain(expectedList);

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task GetFilteredPeople_Ok()
    {
        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);
        MockGetFilteredPeople(_personMock, _people);

        List<PersonAddRequest> list =
        [
            GetPersonAddRequestFixture(),
            _fixture
            .Build<PersonAddRequest>()
            .With(temp => temp.PersonName, "John Wick")
            .With(temp => temp.Email, "john.wick@email.com")
            .With(temp => temp.DateOfBirth, DateTime.Today.AddYears(-30))
            .Create()
        ];
        List<PersonResponse> expectedList = [];

        foreach (PersonAddRequest request in list)
        {
            expectedList.Add(await _personService.AddPerson(request));
        }

        List<PersonResponse> personList = await _personService.GetFilteredPeople(nameof(Person.PersonName), "john wick");

        personList.Should().NotBeEmpty();
        personList.Should().OnlyContain(p => p.PersonName != null &&
                                             p.PersonName.Contains("john wick", StringComparison.OrdinalIgnoreCase));

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region GetSortedPeople

    [Fact]
    public async Task GetSortedPeople_DescendingOrder_ShouldReturnOrderedList()
    {
        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        List<PersonAddRequest> list =
        [
            GetPersonAddRequestFixture(),
            GetPersonAddRequestFixture(),
        ];
        List<PersonResponse> expectedList = [];

        foreach (PersonAddRequest request in list)
        {
            expectedList.Add(await _personService.AddPerson(request));
        }

        List<PersonResponse> personList = await _personService.GetAllPeople();
        List<PersonResponse> sortedList = await _personService.GetSortedPeople(personList, nameof(Person.PersonName), SortOrderOptions.DESC);

        var expectedSortedList = expectedList
        .OrderByDescending(p => p.PersonName)
        .ToList();

        sortedList.Should().BeInDescendingOrder(p => p.PersonName);

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region UpdatePerson

    [Fact]
    public async Task UpdatePerson_ShouldThrowIsNull()
    {
        PersonUpdateRequest? request = null;

        Func<Task> action = async () => await _personService.UpdatePerson(request);

        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task UpdatePerson_PersonID_ShouldThrowIsInvalid()
    {
        PersonUpdateRequest? request = _fixture
        .Build<PersonUpdateRequest>()
        .With(temp => temp.PersonID, Guid.NewGuid())
        .Create();

        Func<Task> action = async () => await _personService.UpdatePerson(request);

        await action.Should().ThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task UpdatePerson_PersonName_ShouldThrowIsNull()
    {
        MockAddCountry(_countryMock, _countries);
        MockGetCountryByCountryName(_countryMock, _countries);

        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        CountryAddRequest countryRequest = GetCountryAddRequestFixture();
        CountryResponse countryResponse = await _countryService.AddCountry(countryRequest);

        PersonAddRequest personRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = await _personService.AddPerson(personRequest);

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();
        personUpdateRequest.PersonName = null;

        Func<Task> action = async () => await _personService.UpdatePerson(personUpdateRequest);

        await action.Should().ThrowAsync<ArgumentNullException>();

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task UpdatePerson_Ok()
    {
        MockAddCountry(_countryMock, _countries);
        MockGetCountryByCountryName(_countryMock, _countries);

        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);

        CountryAddRequest countryRequest = GetCountryAddRequestFixture();

        await _countryService.AddCountry(countryRequest);

        PersonAddRequest personRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = await _personService.AddPerson(personRequest);

        PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();
        personUpdateRequest.PersonName = "Johny Wicko";

        _personMock
            .Setup(r => r.GetPersonByPersonID(personUpdateRequest.PersonID))
            .ReturnsAsync(personUpdateRequest.ToPerson());

        _personMock
            .Setup(r => r.UpdatePerson(It.IsAny<Person>()))
            .ReturnsAsync(personUpdateRequest.ToPerson());

        PersonResponse updatedPerson = await _personService.UpdatePerson(personUpdateRequest);
        PersonResponse? personByID = await _personService.GetPersonByPersonID(updatedPerson.PersonID);

        personByID.Should().Be(updatedPerson);

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    #endregion

    #region DeletePerson

    [Fact]
    public async Task DeletePerson_PersonID_ShouldThrowIsInvalid()
    {
        MockGetPersonByPersonID(_personMock, _people);

        bool isPersonDeleted = await _personService.DeletePerson(Guid.NewGuid());

        isPersonDeleted.Should().BeFalse();

        _personMock.VerifyAll();
    }

    [Fact]
    public async Task DeletePerson_Ok()
    {
        MockAddCountry(_countryMock, _countries);
        MockGetCountryByCountryName(_countryMock, _countries);

        MockAddPerson(_personMock, _people);
        MockGetAllPeople(_personMock, _people);
        MockGetPersonByPersonID(_personMock, _people);
        MockDeletePersonByPersonID(_personMock, _people);

        CountryAddRequest countryRequest = GetCountryAddRequestFixture();

        await _countryService.AddCountry(countryRequest);

        PersonAddRequest personRequest = GetPersonAddRequestFixture();
        PersonResponse personResponse = await _personService.AddPerson(personRequest);
        bool isPersonDeleted = await _personService.DeletePerson(personResponse.PersonID);

        isPersonDeleted.Should().BeTrue();

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    #endregion
}
