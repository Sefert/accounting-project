using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class PersonsInvoiceRepository  : BaseRepository<PersonsInvoice>, IPersonsInvoiceRepository
    {
        public PersonsInvoiceRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}