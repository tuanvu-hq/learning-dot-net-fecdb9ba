using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Core.DTO;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.Core.Services;
using Moq;

namespace ContractsManager.ServiceTest;

public class CountryServiceTest
{
    private readonly ICountryService _service;
    private readonly Mock<ICountryRepository> _mock;
    private readonly List<Country> _countries = [];

    public CountryServiceTest()
    {
        _mock = new Mock<ICountryRepository>(MockBehavior.Strict);
        _service = new CountryService(_mock.Object);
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

    private static void MockGetAllCountries(Mock<ICountryRepository> mock, List<Country> list)
    {
        mock
            .Setup(r => r.GetAllCountries())
            .ReturnsAsync(() => list);
    }

    private static void MockGetCountryByCountryID(Mock<ICountryRepository> mock, List<Country> list)
    {
        mock
            .Setup(r => r.GetCountryByCountryID(It.IsAny<Guid?>()))
            .ReturnsAsync((Guid? id) => list.FirstOrDefault(c => c.CountryID == id));
    }

    private static void MockGetCountryByCountryName(Mock<ICountryRepository> mock, List<Country> list)
    {
        mock
            .Setup(r => r.GetCountryByCountryName(It.IsAny<string>()))
            .ReturnsAsync((string name) => list.FirstOrDefault(c => c.CountryName == name));
    }

    #endregion

    #region AddCountry

    [Fact]
    public async Task AddCountry_Country_ShouldThrowIsNull()
    {
        CountryAddRequest? request = null;

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _service.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_CountryName_ShouldThrowIsNull()
    {
        CountryAddRequest? request = new() { CountryName = null };

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _service.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_CountryName_ShouldThrowIsDuplicate()
    {
        MockAddCountry(_mock, _countries);
        MockGetCountryByCountryName(_mock, _countries);

        CountryAddRequest request1 = new() { CountryName = "Norway" };
        CountryAddRequest request2 = new() { CountryName = "Norway" };

        await _service.AddCountry(request1);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _service.AddCountry(request2);
        });

        _mock.VerifyAll();
    }

    [Fact]
    public async Task AddCountry_Ok()
    {
        MockAddCountry(_mock, _countries);
        MockGetAllCountries(_mock, _countries);
        MockGetCountryByCountryName(_mock, _countries);

        CountryAddRequest request = new() { CountryName = "Norway" };
        CountryResponse response = await _service.AddCountry(request);
        List<CountryResponse> list = await _service.GetAllCountries();

        Assert.NotEqual(Guid.Empty, response.CountryID);
        Assert.Equal(request.CountryName, response.CountryName);
        Assert.Contains(response, list);

        _mock.VerifyAll();
    }

    #endregion

    #region GetAllCountries

    [Fact]
    public async Task GetAllCountries_EmptyList_ShouldReturnEmptyList()
    {
        MockGetAllCountries(_mock, _countries);

        List<CountryResponse> list = await _service.GetAllCountries();

        Assert.Empty(list);

        _mock.VerifyAll();
    }

    [Fact]
    public async Task GetAllCountries_AddFewCountries_ShouldReturnAllAddedCountries()
    {
        MockAddCountry(_mock, _countries);
        MockGetAllCountries(_mock, _countries);
        MockGetCountryByCountryName(_mock, _countries);

        List<CountryAddRequest> list =
        [
            new() { CountryName = "Norway" },
            new() { CountryName = "Finland" },
        ];
        List<CountryResponse> expectedResponseList = [];

        foreach (CountryAddRequest request in list)
        {
            expectedResponseList.Add(await _service.AddCountry(request));
        }

        List<CountryResponse> actualCountryList = await _service.GetAllCountries();

        foreach (CountryResponse expectedResponse in expectedResponseList)
        {
            Assert.Contains(expectedResponse, actualCountryList);
        }

        _mock.VerifyAll();
    }

    #endregion

    #region GetCountryByCountryID

    [Fact]
    public async Task GetCountryByCountryID_NullCountryID_ShouldReturnNull()
    {
        Guid? id = null;

        CountryResponse? response = await _service.GetCountryByCountryID(id);

        Assert.Null(response);
    }

    [Fact]
    public async Task GetCountryByCountryID_Ok()
    {
        MockAddCountry(_mock, _countries);
        MockGetCountryByCountryID(_mock, _countries);
        MockGetCountryByCountryName(_mock, _countries);

        CountryAddRequest request = new() { CountryName = "Norway" };
        CountryResponse expectedResponse = await _service.AddCountry(request);
        CountryResponse? actualResponse = await _service.GetCountryByCountryID(expectedResponse.CountryID);

        Assert.Equal(expectedResponse, actualResponse);

        _mock.VerifyAll();
    }

    #endregion
}
