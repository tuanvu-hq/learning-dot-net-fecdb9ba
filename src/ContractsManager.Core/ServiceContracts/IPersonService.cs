using ContractsManager.Core.DTO;
using ContractsManager.Core.Enums;

namespace ContractsManager.Core.ServiceContracts;

public interface IPersonService
{
    Task<PersonResponse> AddPerson(PersonAddRequest? request);
    Task<List<PersonResponse>> GetAllPeople();
    Task<PersonResponse?> GetPersonByPersonID(Guid? id);
    Task<List<PersonResponse>> GetFilteredPeople(string searchBy, string? searchString);
    Task<List<PersonResponse>> GetSortedPeople(List<PersonResponse> list, string sortBy, SortOrderOptions sortOrder);
    Task<PersonResponse> UpdatePerson(PersonUpdateRequest? request);
    Task<bool> DeletePerson(Guid? id);
}
