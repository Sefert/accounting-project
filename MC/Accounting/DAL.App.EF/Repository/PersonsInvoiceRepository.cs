using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class PersonsInvoiceRepository  : BaseRepositoryAsync<PersonsInvoice>, IPersonsInvoiceRepository
    {
        public PersonsInvoiceRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<PersonsInvoiceDTO>> GetAllPersonInvoicesAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}