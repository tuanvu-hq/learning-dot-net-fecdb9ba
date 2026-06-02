using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace ContractsManager.UI.Controllers;

public class Home() : Controller
{
    [HttpGet]
    [Route("[action]")]
    [AllowAnonymous]
    public async Task<IActionResult> Error()
    {
        IExceptionHandlerPathFeature? exceptionHandler = HttpContext.Features.Get<IExceptionHandlerPathFeature>();

        if (exceptionHandler != null && exceptionHandler.Error != null)
        {
            ViewBag.ErrorMessage = exceptionHandler.Error.Message;
        }

        return View();
    }
}
