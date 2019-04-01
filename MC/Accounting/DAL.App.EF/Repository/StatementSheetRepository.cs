using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class StatementSheetRepository : BaseRepositoryAsync<StatementSheet>, IStatementSheetRepository
    {
        public StatementSheetRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}