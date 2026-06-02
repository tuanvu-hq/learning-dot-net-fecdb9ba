using System.Linq.Expressions;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;

namespace ContractsManager.Core.Domain.RepositoryContracts;

public interface IPersonRepository
{
    Task<Person> AddPerson(Person person);
    Task<List<Person>> GetAllPeople();
    Task<Person?> GetPersonByPersonID(Guid? personID);
    Task<List<Person>> GetFilteredPeople(Expression<Func<Person, bool>> expression);
    Task<Person> UpdatePerson(Person person);
    Task<bool> DeletePersonByPersonID(Guid? personID);
}
