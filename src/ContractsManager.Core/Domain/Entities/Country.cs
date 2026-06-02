using System.ComponentModel.DataAnnotations;

namespace ContractsManager.Core.Domain.Entities;

public class Country
{
    [Key]
    public Guid CountryID { get; set; }
    public string? CountryName { get; set; }
}