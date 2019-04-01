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
        public IPersonRepository Persons =>
            RepositoryProvider.GetRepository<IPersonRepository>();

        public ICompanyPersonRepository CompanyPersons =>
            RepositoryProvider.GetRepository<ICompanyPersonRepository>();

        // no caching, every time new repo is created on access
        public IHoldingCompanyRepository HoldingCompanies =>
            RepositoryProvider.GetRepository<IHoldingCompanyRepository>();

        public IBankRepository Banks =>
            RepositoryProvider.GetRepository<IBankRepository>();

        public IBaseRepositoryAsync<TEntity> BaseRepository<TEntity>() where TEntity : class, IBaseEntity, new() =>
            RepositoryProvider.GetRepositoryForEntity<TEntity>();
     
    }
}