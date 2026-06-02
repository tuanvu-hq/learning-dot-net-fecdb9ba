using System.Linq.Expressions;
using ContractsManager.Core.Domain.Entities;
using ContractsManager.Core.Domain.RepositoryContracts;
using ContractsManager.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContractsManager.Infrastructure.Repositories;

public class PersonRepository(ApplicationDbContext db) : IPersonRepository
{
    private readonly ApplicationDbContext _db = db;

    public async Task<Person> AddPerson(Person person)
    {
        await _db.People.AddAsync(person);
        await _db.SaveChangesAsync();

        return person;
    }

    public async Task<List<Person>> GetAllPeople()
    {
        return await _db.People.Include(p => p.Country).ToListAsync();
    }

    public async Task<List<Person>> GetFilteredPeople(Expression<Func<Person, bool>> expression)
    {
        return await _db.People.Include(p => p.Country).Where(expression).ToListAsync();
    }

    public async Task<Person?> GetPersonByPersonID(Guid? personID)
    {
        return await _db.People.Include(p => p.Country).FirstOrDefaultAsync(temp => temp.PersonID == personID);
    }

    public async Task<Person> UpdatePerson(Person person)
    {
        Person? matchingPerson = await _db.People.FirstOrDefaultAsync(temp => temp.PersonID == person.PersonID);

        if (matchingPerson == null) return person;

        matchingPerson.PersonID = person.PersonID;
        matchingPerson.PersonName = person.PersonName;
        matchingPerson.Email = person.Email;
        matchingPerson.DateOfBirth = person.DateOfBirth;
        matchingPerson.Gender = person.Gender?.ToString();
        matchingPerson.CountryID = person.CountryID;
        matchingPerson.Address = person.Address;
        matchingPerson.ReceiveNewsLetters = person.ReceiveNewsLetters;

        await _db.SaveChangesAsync();

        return matchingPerson;
    }

    public async Task<bool> DeletePersonByPersonID(Guid? personID)
    {
        _db.People.RemoveRange(_db.People.Where(temp => temp.PersonID == personID));

        int rowsDeleted = await _db.SaveChangesAsync();

        return rowsDeleted > 0;
    }
}
