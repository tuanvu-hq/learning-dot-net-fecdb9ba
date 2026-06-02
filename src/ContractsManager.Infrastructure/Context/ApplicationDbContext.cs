using System.Text.Json;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.IdentityEntities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ContractsManager.Infrastructure.Context;

public class ApplicationDbContext(DbContextOptions options) : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>(options)
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public virtual DbSet<Country> Countries { get; set; }
    public virtual DbSet<Person> People { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Country>().ToTable("Countries");
        modelBuilder.Entity<Person>().ToTable("People");

        SeedDB(modelBuilder);
    }

    private static void SeedDB(ModelBuilder modelBuilder)
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;

        SeedData<Country>(modelBuilder, Path.Combine(baseDir, "Assets", "countries.json"));
        SeedData<Person>(modelBuilder, Path.Combine(baseDir, "Assets", "persons.json"));
    }

    private static void SeedData<T>(ModelBuilder modelBuilder, string path) where T : class
    {
        try
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"[Seed Warning] File not found: {path}");

                return;
            }

            string json = File.ReadAllText(path);
            if (string.IsNullOrWhiteSpace(json)) return;

            List<T>? data = System.Text.Json.JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);

            if (data != null && data.Count != 0)
            {
                modelBuilder.Entity<T>().HasData(data);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Seed Error] Failed to seed {typeof(T).Name}: {ex.Message}");
        }
    }
}
