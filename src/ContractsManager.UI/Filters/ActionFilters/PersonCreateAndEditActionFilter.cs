using ContractsManager.Core.DTO;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.UI.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ContractsManager.UI.Filters.ActionFilters;

public class PersonCreateAndEditActionFilter(ICountryService service) : IAsyncActionFilter
{
    private readonly ICountryService _service = service;

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        if (context.Controller is PersonController controller && !controller.ModelState.IsValid)
        {
            var request = context.ActionArguments["request"];

            List<CountryResponse> countries = await _service.GetAllCountries();

            controller.ViewBag.Countries = new SelectList(countries, nameof(CountryResponse.CountryID), nameof(CountryResponse.CountryName));

            context.Result = controller.View(request);

            return;
        }

        await next();
    }
}
