using System.Collections.Generic;
using System.Threading.Tasks;
using Contracts.DAL.App.Repositories;
using DAL.Base.EF.Repositories;
using Domain;
using DTO;
using Microsoft.EntityFrameworkCore;

namespace DAL.App.EF.Repository
{
    public class SettingRepository : BaseRepositoryAsync<Setting>, ISettingRepository
    {
        public SettingRepository(AppDbContext repositoryDbContext) : base(repositoryDbContext)
        {
        }

        public Task<IEnumerable<SettingDTO>> GetAllSettingsAsync()
        {
            throw new System.NotImplementedException();
        }
    }
}