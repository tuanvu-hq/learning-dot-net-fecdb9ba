using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.UI.Filters.ActionFilters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContractsManager.UI.Controllers;

[Route("[controller]")]
public class PersonController(IPersonService personService, ICountryService countryService, ILogger<PersonController> logger) : Controller
{
    private readonly IPersonService _personService = personService;
    private readonly ICountryService _countryService = countryService;
    private readonly ILogger<PersonController> _logger = logger;

    [HttpGet]
    [Route("[action]")]
    [Route("/")]
    [ServiceFilter(typeof(PersonListActionFilter))]
    public async Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
    {
        List<PersonResponse> people = await _personService.GetFilteredPeople(searchBy, searchString);
        List<PersonResponse> sortedPeople = await _personService.GetSortedPeople(people, sortBy, sortOrder);

        ViewBag.SearchFields = new Dictionary<string, string>()
        {
            { nameof(PersonResponse.PersonName), "Person name" },
            { nameof(PersonResponse.Email), "Email" },
            { nameof(PersonResponse.DateOfBirth), "Date of birth" },
            { nameof(PersonResponse.Gender), "Gender" },
            { nameof(PersonResponse.CountryID), "Country" },
            { nameof(PersonResponse.Address), "Address" },
        };

        return View(sortedPeople);
    }

    [HttpGet]
    [Route("[action]")]
    public async Task<IActionResult> Create()
    {
        List<CountryResponse> countries = await _countryService.GetAllCountries();

        ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

        return View();
    }

    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> Create(PersonAddRequest request)
    {
        if (!ModelState.IsValid)
        {
            List<CountryResponse> countries = await _countryService.GetAllCountries();

            ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

            return View(request);
        }

        await _personService.AddPerson(request);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("[action]/{id}")]
    public async Task<IActionResult> Edit(Guid? id)
    {
        PersonResponse? response = await _personService.GetPersonByPersonID(id);

        if (response == null) return RedirectToAction("Index");

        PersonUpdateRequest personUpdateRequest = response.ToPersonUpdateRequest();
        List<CountryResponse> countries = await _countryService.GetAllCountries();

        ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

        return View(personUpdateRequest);
    }

    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> Edit(PersonUpdateRequest request)
    {
        PersonResponse? response = await _personService.GetPersonByPersonID(request.PersonID);

        if (response == null) return RedirectToAction("Index");

        if (!ModelState.IsValid)
        {
            List<CountryResponse> countries = await _countryService.GetAllCountries();

            ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

            return View(request);
        }

        await _personService.UpdatePerson(request);

        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("[action]/{id}")]
    public async Task<IActionResult> Delete(Guid? id)
    {
        PersonResponse? response = await _personService.GetPersonByPersonID(id);

        if (response == null) return RedirectToAction("Index");

        return View(response);
    }

    [HttpPost]
    [Route("[action]")]
    public async Task<IActionResult> Delete(PersonUpdateRequest request)
    {
        PersonResponse? response = await _personService.GetPersonByPersonID(request.PersonID);

        if (response == null) return RedirectToAction("Index");

        if (response.PersonName != request.PersonName)
        {
            ModelState.AddModelError("PersonName", "The name entered does not match the person you are trying to delete.");

            return View(response);
        }

        await _personService.DeletePerson(request.PersonID);

        return RedirectToAction("Index");
    }
}
