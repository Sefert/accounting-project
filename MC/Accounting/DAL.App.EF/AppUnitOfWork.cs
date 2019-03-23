using System;
using System.Collections.Generic;
using Contracts.DAL.App;
using Contracts.DAL.App.Repositories;
using DAL.App.EF.Repository;
using DAL.Base.EF;

namespace DAL.App.EF
{
    public class AppUnitOfWork : BaseUnitOfWork, IAppUnitOfWork
    {
        private Dictionary<Type, object> _repositoryCasche = new Dictionary<Type, object>();
            
        public AppUnitOfWork(AppDbContext unitOfWorkDbContext) : base(unitOfWorkDbContext)
        {
        }

        private IBankRepository _bankRepository;

        public IBankRepository Banks => GetOrCreateRepository<IBankRepository>(
            CreateBankRepo);
            //dbContext => new BankRepository(dbContext));

        public IBankRepository CreateBankRepo(AppDbContext context)
        {
            return new BankRepository(context);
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