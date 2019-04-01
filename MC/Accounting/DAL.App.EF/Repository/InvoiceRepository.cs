using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class InvoiceRepository : BaseRepositoryAsync<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}