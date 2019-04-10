using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class PersonRepository : BaseRepositoryAsync<Person>, IPersonRepository
    {
        public PersonRepository(DbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<PersonDTO>> GetAllPersonsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}