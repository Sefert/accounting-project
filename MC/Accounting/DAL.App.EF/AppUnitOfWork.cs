using System;
using System.Collections.Generic;
using Contracts.DAL.App;
using Contracts.DAL.App.Repositories;
using DAL.App.EF.Repository;
using DAL.Base.EF;
using Domain;

namespace DAL.App.EF
{
    public class AppUnitOfWork : BaseUnitOfWork, IAppUnitOfWork
    {
        private Dictionary<Type, object> _repositoryCasche = new Dictionary<Type, object>();
            
        public AppUnitOfWork(AppDbContext unitOfWorkDbContext) : base(unitOfWorkDbContext)
        {
        }


        public IBankRepository Banks => GetOrCreateRepository<IBankRepository>(
            CreateBankRepo);

        public IHoldingCompanyRepository HoldingCompanies => GetOrCreateRepository<IHoldingCompanyRepository>(
            CreateHoldingCompanyRepo);
        public IPersonRepository Persons => GetOrCreateRepository<IPersonRepository>(
            CreatePersonRepo);
        public ICompanyPersonRepository CompanyPersons => GetOrCreateRepository<ICompanyPersonRepository>(
            CreateCompanyPersonRepo);

        

        public IHoldingCompanyRepository CreateHoldingCompanyRepo(AppDbContext context)
        {
            return new HoldingCompanyRepository(context);
        }
        
        public IBankRepository CreateBankRepo(AppDbContext context)
        {
            return new BankRepository(context);
        }
        
        public IPersonRepository CreatePersonRepo(AppDbContext context)
        {
            return new PersonRepository(context);
        }
        
        
        public ICompanyPersonRepository CreateCompanyPersonRepo(AppDbContext context)
        {
            return new CompanyPersonRepository(context);
        }
        //public IBankRepository Banks => _bankRepository ?? 
        //                                (_bankRepository = new BankRepository((AppDbContext)UnitOfWorkDbContext));
        //v1.public IBankRepository Banks => new BankRepository((AppDbContext)UnitOfWorkDbContext);

        private TRepo GetOrCreateRepository<TRepo>(Func<AppDbContext, TRepo> repoCreationMethod)
        {          
            if (_repositoryCasche.ContainsKey(typeof(TRepo)))
            {
                return (TRepo)_repositoryCasche[typeof(TRepo)];
            }

            var repoObj = repoCreationMethod((AppDbContext) UnitOfWorkDbContext);
            _repositoryCasche.Add(typeof(TRepo), repoObj);
            return repoObj;
        }
        
    }
}