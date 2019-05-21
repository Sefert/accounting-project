using Contracts.DAL.App.Repositories;
using DAL.App.EF.Repository;
using DAL.Base.EF.Helpers;

namespace DAL.App.EF.Helpers
{
    public class AppRepositoryFactory : BaseRepositoryFactory<AppDbContext>
    {

        public AppRepositoryFactory()
        {
            RegisterRepositories();
        }

        private void RegisterRepositories()
        {
            //AddToCreationMethods<IBankRepository>(dataContext => new BankRepository(dataContext));
            AddToCreationMethods<IHoldingCompanyRepository>(dataContext => new HoldingCompanyRepository(dataContext));
            AddToCreationMethods<IBankRepository>(dataContext => new BankRepository(dataContext));
        }
            // add to dictionary all the repo creation methods we might need!
            
            //RepositoryCreationMethods.Add(typeof(IPersonRepository), 
            //    dataContext => new  PersonRepository(dataContext));
            /*RepositoryCreationMethods.Add(typeof(IBankRepository), 
                dataContext => new  BankRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IHoldingCompanyRepository), 
                dataContext => new  HoldingCompanyRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(ICurrencyRepository), 
                dataContext => new  CurrencyRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IPersonRepository), 
                dataContext => new  PersonRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IDepartmentRepository), 
                dataContext => new  DepartmentRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IInvoiceRepository), 
                dataContext => new  InvoiceRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IInvoiceRowRepository), 
                dataContext => new  InvoiceRowRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(ISettingRepository), 
                dataContext => new  SettingRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IStatementSheetRepository), 
                dataContext => new  StatementSheetRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IStatementReportRepository), 
                dataContext => new  StatementReportRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(ICommodityRepository), 
                dataContext => new  CommodityRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IWarehouseRepository), 
                dataContext => new  WarehouseRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IPersonsInvoiceRepository), 
                dataContext => new  PersonsInvoiceRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(ITransactionRepository), 
                dataContext => new  TransactionRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(IFiscalYearRepository), 
                dataContext => new  BankRepository((AppDbContext)dataContext));
            RepositoryCreationMethods.Add(typeof(ICompanyPersonRepository), 
                dataContext => new  CompanyPersonRepository((AppDbContext)dataContext));*/
    }
}