```cs
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Services;
using Moq;

namespace ContractsManager.ServiceTest;

public class CountryServiceTest
{
    private readonly CountryService _service;
    private readonly Mock<ICountryRepository> _mock;
    private readonly List<Country> _countries;

    public CountryServiceTest()
    {
        _countries = [];
        _mock = SetupMock();
        _service = new CountryService(_mock.Object);
    }

    #region Mock

    private Mock<ICountryRepository> SetupMock()

    {
        Mock<ICountryRepository> mock = new();

        mock
            .Setup(r => r.AddCountry(It.IsAny<Country>()))
            .ReturnsAsync((Country country) =>
            {
                _countries.Add(country);

                return country;
            });

        mock
            .Setup(r => r.GetAllCountries())
            .ReturnsAsync(() => _countries);

        mock
            .Setup(r => r.GetCountryByCountryID(It.IsAny<Guid?>()))
            .ReturnsAsync((Guid? id) => _countries.FirstOrDefault(c => c.CountryID == id));

        mock
            .Setup(r => r.GetCountryByCountryName(It.IsAny<string>()))
            .ReturnsAsync((string name) => _countries.FirstOrDefault(c => c.CountryName == name));

        return mock;
    }

    #endregion

    #region AddCountry

    [Fact]
    public async Task AddCountry_CountryIsNull()
    {
        CountryAddRequest? request = null;

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _service.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_CountryNameIsNull()
    {
        CountryAddRequest? request = new() { CountryName = null };

        await Assert.ThrowsAsync<ArgumentNullException>(async () =>
        {
            await _service.AddCountry(request);
        });
    }

    [Fact]
    public async Task AddCountry_CountryNameIsDuplicate()
    {
        CountryAddRequest request1 = new() { CountryName = "Norway" };
        CountryAddRequest request2 = new() { CountryName = "Norway" };

        await _service.AddCountry(request1);

        await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _service.AddCountry(request2);
        });
    }

    [Fact]
    public async Task AddCountry_Ok()
    {
        CountryAddRequest request = new() { CountryName = "Norway" };
        CountryResponse response = await _service.AddCountry(request);
        List<CountryResponse> list = await _service.GetAllCountries();

        Assert.NotEqual(Guid.Empty, response.CountryID);
        Assert.Equal(request.CountryName, response.CountryName);
        Assert.Contains(response, list);
    }

    #endregion

    #region GetAllCountries

    [Fact]
    public async Task GetAllCountries_EmptyList_ShouldReturnEmptyList()
    {
        List<CountryResponse> list = await _service.GetAllCountries();

        Assert.Empty(list);
    }

    [Fact]
    public async Task GetAllCountries_AddFewCountries_ShouldReturnAllAddedCountries()
    {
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
    public async Task GetCountryByCountryID_ValidCountryID_ShouldReturnMatchingCountry()
    {
        CountryAddRequest request = new() { CountryName = "Norway" };
        CountryResponse expectedResponse = await _service.AddCountry(request);

        CountryResponse? actualResponse = await _service.GetCountryByCountryID(expectedResponse.CountryID);

        Assert.Equal(expectedResponse, actualResponse);
    }

    #endregion
}
```
