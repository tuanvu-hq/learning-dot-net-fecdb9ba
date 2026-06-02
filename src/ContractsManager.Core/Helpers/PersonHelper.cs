using System.Runtime.CompilerServices;
using ContractsManager.Core.Domain.Entities;

namespace ContractsManager.Core.Helpers;

public static class PersonHelper
{
    public static void ThrowIfDuplicateName(
        string? name,
        IEnumerable<Person?> persons,
        [CallerArgumentExpression(nameof(name))] string? paramName = null)
    {
        if (persons.Any(person => person?.PersonName == name))
        {
            throw new ArgumentException($"The name '{name}' already exists.", paramName);
        }
    }
}
