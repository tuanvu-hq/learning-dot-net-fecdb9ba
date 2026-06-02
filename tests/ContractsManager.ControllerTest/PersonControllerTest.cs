using AutoFixture;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.UI.Controllers;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ContractsManager.ControllerTest;

public class PersonControllerTest
{
    private readonly ICountryService _countryService;
    private readonly IPersonService _personService;
    private readonly Mock<ICountryService> _countryMock;
    private readonly Mock<IPersonService> _personMock;
    private readonly Mock<ILogger<PersonController>> _controllerMock;
    private readonly Fixture _fixture;
    private readonly List<Country> _countries = [];
    private readonly List<Person> _people = [];

    public PersonControllerTest()
    {
        _countryMock = new Mock<ICountryService>(MockBehavior.Strict);
        _personMock = new Mock<IPersonService>(MockBehavior.Strict);
        _controllerMock = new Mock<ILogger<PersonController>>(MockBehavior.Strict);
        _fixture = new Fixture();

        _countryService = _countryMock.Object;
        _personService = _personMock.Object;
    }

    #region Mock

    #endregion


    #region Index

    [Fact]
    public async Task Index_Ok_GET()
    {
        List<PersonResponse> list = _fixture.Create<List<PersonResponse>>();
        PersonController controller = new(_personService, _countryService, _controllerMock.Object);

        _personMock
            .Setup(s => s.GetFilteredPeople(It.IsAny<string>(), It.IsAny<string?>()))
            .ReturnsAsync(list);

        _personMock
            .Setup(s => s.GetSortedPeople(It.IsAny<List<PersonResponse>>(), It.IsAny<string>(), It.IsAny<SortOrderOptions>()))
            .ReturnsAsync(list);

        IActionResult actionResult = await controller.Index(_fixture.Create<string>(), _fixture.Create<string?>(), _fixture.Create<string>(), _fixture.Create<SortOrderOptions>());
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<IEnumerable<PersonResponse>>();
        viewResult.ViewData.Model.Should().Be(list);

        _personMock.VerifyAll();
    }

    #endregion

    #region Create

    [Fact]
    public async Task Create_Ok_GET()
    {
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        _countryMock
            .Setup(s => s.GetAllCountries())
            .ReturnsAsync(countries);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);

        IActionResult actionResult = await controller.Create();
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeNull();

        _countryMock.VerifyAll();
        _personMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ModelError_ShouldReturnCreateView_POST()
    {
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();
        PersonAddRequest request = _fixture.Create<PersonAddRequest>();
        PersonResponse response = _fixture.Create<PersonResponse>();

        _countryMock
            .Setup(s => s.GetAllCountries())
            .ReturnsAsync(countries);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);

        controller.ModelState.AddModelError(nameof(Person.PersonName), $"{nameof(Person.PersonName)} cannot be blank");

        IActionResult actionResult = await controller.Create(request);
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<PersonAddRequest>();
        viewResult.ViewData.Model.Should().Be(request);

        _countryMock.VerifyAll();
        _personMock.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_Ok_POST()
    {
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();
        PersonAddRequest request = _fixture.Create<PersonAddRequest>();
        PersonResponse response = _fixture.Create<PersonResponse>();

        _personMock
            .Setup(s => s.AddPerson(It.IsAny<PersonAddRequest>()))
            .ReturnsAsync(response);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);

        IActionResult actionResult = await controller.Create(request);
        RedirectToActionResult redirectToAction = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectToAction.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region Edit

    [Fact]
    public async Task Edit_Ok_GET()
    {
        PersonResponse response = _fixture.Build<PersonResponse>()
            .With(p => p.Gender, GenderOptions.Male.ToString())
            .Create();
        PersonUpdateRequest updateRequest = response.ToPersonUpdateRequest();
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        _countryMock
            .Setup(s => s.GetAllCountries())
            .ReturnsAsync(countries);

        _personMock
            .Setup(s => s.GetPersonByPersonID(response.PersonID))
            .ReturnsAsync(response);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Edit(response.PersonID);
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<PersonUpdateRequest>();
        viewResult.ViewData.Model.Should().BeEquivalentTo(updateRequest);

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Edit_PersonNotFound_ShouldRedirectToIndex_GET()
    {
        _personMock
            .Setup(s => s.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync((PersonResponse?)null);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Edit(Guid.NewGuid());
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Edit_PersonNotFound_ShouldRedirectToIndex_POST()
    {
        PersonUpdateRequest request = _fixture.Create<PersonUpdateRequest>();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync((PersonResponse?)null);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Edit(request);
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Edit_ModelError_ShouldReturnEditView_POST()
    {
        PersonUpdateRequest request = _fixture.Create<PersonUpdateRequest>();
        PersonResponse response = _fixture.Create<PersonResponse>();
        List<CountryResponse> countries = _fixture.Create<List<CountryResponse>>();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync(response);

        _countryMock
            .Setup(s => s.GetAllCountries())
            .ReturnsAsync(countries);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        controller.ModelState.AddModelError(nameof(Person.PersonName), $"{nameof(Person.PersonName)} cannot be blank");
        IActionResult actionResult = await controller.Edit(request);
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<PersonUpdateRequest>();
        viewResult.ViewData.Model.Should().Be(request);

        _countryMock.VerifyAll();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Edit_ValidRequest_ShouldRedirectToIndex_POST()
    {
        PersonUpdateRequest request = _fixture.Create<PersonUpdateRequest>();
        PersonResponse response = _fixture.Create<PersonResponse>();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync(response);

        _personMock
            .Setup(s => s.UpdatePerson(It.IsAny<PersonUpdateRequest>()))
            .ReturnsAsync(response);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Edit(request);
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion

    #region Delete

    [Fact]
    public async Task Delete_Ok_GET()
    {
        PersonResponse response = _fixture.Create<PersonResponse>();

        _personMock
            .Setup(s => s.GetPersonByPersonID(response.PersonID))
            .ReturnsAsync(response);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Delete(response.PersonID);
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<PersonResponse>();
        viewResult.ViewData.Model.Should().Be(response);

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Delete_PersonNotFound_ShouldRedirectToIndex_GET()
    {
        _personMock
            .Setup(s => s.GetPersonByPersonID(It.IsAny<Guid?>()))
            .ReturnsAsync((PersonResponse?)null);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Delete(Guid.NewGuid());
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Delete_PersonNotFound_ShouldRedirectToIndex_POST()
    {
        PersonUpdateRequest request = _fixture.Create<PersonUpdateRequest>();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync((PersonResponse?)null);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Delete(request);
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Delete_NameMismatch_ShouldReturnViewWithModelError_POST()
    {
        PersonResponse response = _fixture.Create<PersonResponse>();
        PersonUpdateRequest request = _fixture.Build<PersonUpdateRequest>()
            .With(p => p.PersonID, response.PersonID)
            .With(p => p.PersonName, "wrong name")
            .Create();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync(response);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Delete(request);
        ViewResult viewResult = Assert.IsType<ViewResult>(actionResult);

        viewResult.ViewData.Model.Should().BeAssignableTo<PersonResponse>();
        viewResult.ViewData.Model.Should().Be(response);

        controller.ModelState.IsValid.Should().BeFalse();
        controller.ModelState.Should().ContainKey("PersonName");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    [Fact]
    public async Task Delete_Ok_POST()
    {
        PersonResponse response = _fixture.Create<PersonResponse>();
        PersonUpdateRequest request = _fixture.Build<PersonUpdateRequest>()
            .With(p => p.PersonID, response.PersonID)
            .With(p => p.PersonName, response.PersonName)
            .Create();

        _personMock
            .Setup(s => s.GetPersonByPersonID(request.PersonID))
            .ReturnsAsync(response);

        _personMock
            .Setup(s => s.DeletePerson(request.PersonID))
            .ReturnsAsync(true);

        PersonController controller = new(_personService, _countryService, _controllerMock.Object);
        IActionResult actionResult = await controller.Delete(request);
        RedirectToActionResult redirectResult = Assert.IsType<RedirectToActionResult>(actionResult);

        redirectResult.ActionName.Should().Be("Index");

        _countryMock.VerifyNoOtherCalls();
        _personMock.VerifyAll();
    }

    #endregion
}