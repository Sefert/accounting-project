using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;

namespace DAL.App.EF.Repository
{
    public class StatementReport : BaseRepositoryAsync<Domain.StatementReport>, IStatementReportRepository
    {
        public StatementReport(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }
    }
}