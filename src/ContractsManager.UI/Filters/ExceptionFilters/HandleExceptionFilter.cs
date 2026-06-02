using Microsoft.AspNetCore.Mvc.Filters;

namespace ContractsManager.UI.Filters.ExceptionFilters;

public class HandleExceptionFilter(ILogger<HandleExceptionFilter> logger) : IExceptionFilter
{
    private readonly ILogger<HandleExceptionFilter> _logger = logger;

    public void OnException(ExceptionContext context)
    {
        _logger.LogError("{FilterName}.{MethodName} - {ExceptionType} - {ExceptionMessage}", nameof(HandleExceptionFilter), nameof(OnException), context.Exception.GetType().ToString(), context.Exception.Message);
    }
}
