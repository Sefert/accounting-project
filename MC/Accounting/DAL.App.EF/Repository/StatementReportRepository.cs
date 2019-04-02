using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;

namespace DAL.App.EF.Repository
{
    public class StatementReportRepository : BaseRepositoryAsync<Domain.StatementReport>, IStatementReportRepository
    {
        public StatementReportRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}