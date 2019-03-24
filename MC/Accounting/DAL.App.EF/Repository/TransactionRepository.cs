using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class TransactionRepository  : BaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}