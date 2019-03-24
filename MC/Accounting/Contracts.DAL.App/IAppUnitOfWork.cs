using Contracts.DAL.App.Repositories;

namespace Contracts.DAL.App
{
    public interface IAppUnitOfWork : IUnitOfWork
    {
        IBankRepository Banks { get; }
        IHoldingCompanyRepository HoldingCompanies { get; }
    }
}