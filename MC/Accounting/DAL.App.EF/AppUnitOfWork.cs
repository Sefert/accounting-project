using System;
using System.Collections.Generic;
using Contracts.DAL.App;
using Contracts.DAL.App.Repositories;
using Contracts.DAL.Base;
using Contracts.DAL.Base.Helpers;
using Contracts.DAL.Base.Repositories;
using DAL.App.EF.Repository;
using DAL.Base.EF;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF
{
    public class AppUnitOfWork : BaseUnitOfWork, IAppUnitOfWork
    {
        public AppUnitOfWork(AppDbContext dataContext, IRepositoryProvider repositoryProvider) : base(dataContext, repositoryProvider)
        {
        }
        
        // no caching, every time new repo is created on access
        public IPersonRepository Persons =>
            RepositoryProvider.GetRepository<IPersonRepository>();
        public ICompanyPersonRepository CompanyPersons =>
            RepositoryProvider.GetRepository<ICompanyPersonRepository>();
        public IInvoiceRepository Invoices =>
            RepositoryProvider.GetRepository<IInvoiceRepository>();
        public IProjectRepository Projects  =>
            RepositoryProvider.GetRepository<IProjectRepository>();
        public IPersonsInvoiceRepository PersonsInvoices  =>
            RepositoryProvider.GetRepository<IPersonsInvoiceRepository>();
        public IDepartmentRepository Departments  =>
            RepositoryProvider.GetRepository<IDepartmentRepository>();
        public IInvoiceRowRepository InvoiceRows  =>
            RepositoryProvider.GetRepository<IInvoiceRowRepository>();
        public ISettingRepository Settings  =>
            RepositoryProvider.GetRepository<ISettingRepository>();
        public IWarehouseRepository Warehouses  =>
            RepositoryProvider.GetRepository<IWarehouseRepository>();
        public ICommodityRepository Commodities  =>
            RepositoryProvider.GetRepository<ICommodityRepository>();
        public IFiscalYearRepository FiscalYears  =>
            RepositoryProvider.GetRepository<IFiscalYearRepository>();
        public IStatementSheetRepository StatementSheets  =>
            RepositoryProvider.GetRepository<IStatementSheetRepository>();
        public IStatementReportRepository StatementReports  =>
            RepositoryProvider.GetRepository<IStatementReportRepository>();
        public ITransactionRepository Transactions  =>
            RepositoryProvider.GetRepository<ITransactionRepository>();
        public ICurrencyRepository Currencies  =>
            RepositoryProvider.GetRepository<ICurrencyRepository>();
        public IHoldingCompanyRepository HoldingCompanies =>
            RepositoryProvider.GetRepository<IHoldingCompanyRepository>();
        public IBankRepository Banks =>
            RepositoryProvider.GetRepository<IBankRepository>();
     
    }
}