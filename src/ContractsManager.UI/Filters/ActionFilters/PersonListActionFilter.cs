using ContractsManager.Core.DTO;
using ContractsManager.UI.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;

namespace ContractsManager.UI.Filters.ActionFilters;

public class PersonListActionFilter(ILogger<PersonListActionFilter> logger) : IActionFilter
{
    private readonly ILogger<PersonListActionFilter> _logger = logger;

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogActionTrace(nameof(PersonListActionFilter), nameof(OnActionExecuted));

        PersonController controller = (PersonController)context.Controller;
        IDictionary<string, object?>? parameters = (IDictionary<string, object?>?)context.HttpContext.Items["arguments"];

        if (parameters != null)
        {
            if (parameters.TryGetValue("searchBy", out object? searchByObj))
            {
                controller.ViewData["CurrentSearchBy"] = Convert.ToString(searchByObj);
            }

            if (parameters.TryGetValue("searchString", out object? searchStringObj))
            {
                controller.ViewData["CurrentSearchString"] = Convert.ToString(searchStringObj);
            }

            if (parameters.TryGetValue("sortBy", out object? sortByObj))
            {
                controller.ViewData["CurrentSortBy"] = Convert.ToString(sortByObj);
            }

            if (parameters.TryGetValue("sortOrder", out object? sortOrderObj))
            {
                controller.ViewData["CurrentSortOrder"] = Convert.ToString(sortOrderObj);
            }
        }
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogActionTrace(nameof(PersonListActionFilter), nameof(OnActionExecuting));

        context.HttpContext.Items["arguments"] = context.ActionArguments;

        if (context.ActionArguments.TryGetValue("searchBy", out var searchByObj))
        {
            string? searchBy = Convert.ToString(searchByObj);

            if (!string.IsNullOrEmpty(searchBy))
            {
                var searchByOptions = new List<string>()
                {
                    nameof(PersonResponse.PersonName),
                    nameof(PersonResponse.Email),
                    nameof(PersonResponse.DateOfBirth),
                    nameof(PersonResponse.Gender),
                    nameof(PersonResponse.CountryID),
                    nameof(PersonResponse.Address),
                };

                if (!searchByOptions.Contains(searchBy))
                {
                    _logger.LogInvalidSearchBy(searchBy);

                    context.ActionArguments["searchBy"] = nameof(PersonResponse.PersonName);
                }
            }
        }
    }
}

public static partial class LogExtensions
{
    [LoggerMessage(EventId = 0, Level = LogLevel.Information, Message = "{FilterName}.{MethodName}")]
    public static partial void LogActionTrace(this ILogger logger, string filterName, string methodName);

    [LoggerMessage(EventId = 1, Level = LogLevel.Information, Message = "PersonsListActionFilter - OnActionExecuting - searchBy {SearchBy} not valid")]
    public static partial void LogInvalidSearchBy(this ILogger logger, string searchBy);
}