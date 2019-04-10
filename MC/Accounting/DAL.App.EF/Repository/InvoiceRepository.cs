using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class InvoiceRepository : BaseRepositoryAsync<Invoice>, IInvoiceRepository
    {
        public InvoiceRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<InvoiceDTO>> GetAllInvoicesAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}