using ContractsManager.UI.StartupExtensions;
using Project.Main.Middleware;
using Scalar.AspNetCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureServices(builder.Configuration);

builder.Host.UseSerilog((context, services, configuration) =>
{
    configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseStatusCodePagesWithReExecute("/Error");
    app.UseHsts();
    app.UseExceptionHandlingMiddleware();
}

if (!builder.Environment.IsEnvironment("Test"))
{
    // Rotativa.AspNetCore.RotativaConfiguration.Setup("wwwroot", wkhtmltopdfRelativePath: "Rotativa");
}

app.MapGet("/hello", () => "Hello World!");

// 1. Logging & Diagnostics (Catch errors, log details, and monitor requests as early as possible)
app.UseHttpLogging();
// 2. Security & Protocol Enforcement (Force secure connections right at the front door)
app.UseHttpsRedirection();
// 3. Static Files (Serve files like CSS, JS, and images immediately without running routing engines)
app.UseStaticFiles();
// 4. Routing (Analyze the URL to determine which Controller/Action should handle this request)
app.UseRouting();
// 5. Authentication & Authorization (Find out WHO the user is before letting them access the route)
app.UseAuthentication();
app.UseAuthorization();
// 6. Endpoint Execution (Finally, execute the controller action and return the response)
app.MapControllers();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);

// Standard default fallback routing
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();

// enable to auto-generate Program
public partial class Program { }