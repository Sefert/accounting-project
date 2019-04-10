using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class TransactionRepository  : BaseRepositoryAsync<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<TransactionDTO>> GetAllTransactionsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}