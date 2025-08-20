using SchoolMedicalManagement.Repositories.KietLG;
using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Services.KietLG
{
    public class IncidentTypeKietLgService
    {
        private readonly IncidentTypeKietLgRepository _repo;

        public IncidentTypeKietLgService() =>
         _repo ??= new IncidentTypeKietLgRepository();
        public async Task<List<IncidentTypeKietLg>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<IncidentTypeKietLg?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }
        public async Task<int> CreateAsync(IncidentTypeKietLg entity)
        {
            return await _repo.CreateAsync(entity);
        }
        public async Task<int> UpdateAsync(IncidentTypeKietLg entity)
        {
            return await _repo.UpdateAsync(entity);
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repo.GetByIdAsync(id);
            if (entity == null) return false;
            return await _repo.RemoveAsync(entity);
        }
    }
}
