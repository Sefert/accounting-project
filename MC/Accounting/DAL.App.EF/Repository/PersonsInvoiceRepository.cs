using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class PersonsInvoiceRepository  : BaseRepositoryAsync<PersonsInvoice>, IPersonsInvoiceRepository
    {
        public PersonsInvoiceRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}