using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using DTO;

namespace DAL.App.EF.Repository
{
    public class StatementReportRepository : BaseRepositoryAsync<Domain.StatementReport>, IStatementReportRepository
    {
        public StatementReportRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<StatementReportDTO>> GetAllStatementReportsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}