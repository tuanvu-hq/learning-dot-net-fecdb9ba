using ContractsManager.Core.Domain.IdentityEntities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Core.ServiceContracts;
using ContractsManager.Core.Services;
using ContractsManager.Infrastructure.Context;
using ContractsManager.Infrastructure.Repositories;
using ContractsManager.UI.Filters.ActionFilters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContractsManager.UI.StartupExtensions;

public static class ConfigureServicesExtension
{
    public static void ConfigureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Core Framework & Infrastructure
        services.AddControllersWithViews(options =>
        {
            options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
        });
        services.AddOpenApi(); // OpenAPI/Swagger generation
        services.AddHttpLogging(options => { }); // Diagnostic HTTP logging

        // 2. Database Context
        // Must be registered before Identity so EF stores can resolve it cleanly
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        // 3. Identity & Authentication
        services
            .AddIdentity<ApplicationUser, ApplicationRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // 4. Authorization
        services
        .AddAuthorizationBuilder()
        .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        // 5. Authentication Cookie Customization
        // MUST be placed after AddIdentity, otherwise Identity's internal defaults will overwrite this
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
        });

        // 6. Application Repositories (Data Access Layer)
        services.AddScoped<ICountryRepository, CountryRepository>();
        services.AddScoped<IPersonRepository, PersonRepository>();

        // 7. Application Services (Business Logic Layer)
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<IPersonService, PersonService>();

        // 8. Action Filters
        services.AddScoped<PersonListActionFilter>();
    }
}