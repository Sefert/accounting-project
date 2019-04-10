using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class StatementSheetRepository : BaseRepositoryAsync<StatementSheet>, IStatementSheetRepository
    {
        public StatementSheetRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<StatementSheetDTO>> GetAllStatementSheetsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}