using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class InvoiceRowRepository : BaseRepositoryAsync<InvoiceRow> , IInvoiceRowRepository
    {
        public InvoiceRowRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}