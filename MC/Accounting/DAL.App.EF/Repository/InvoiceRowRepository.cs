using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class InvoiceRowRepository : BaseRepositoryAsync<InvoiceRow> , IInvoiceRowRepository
    {
        public InvoiceRowRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<InvoiceRowDTO>> GetAllInvoiceRowsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}