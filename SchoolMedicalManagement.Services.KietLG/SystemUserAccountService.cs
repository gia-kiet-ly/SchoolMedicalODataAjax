using SchoolMedicalManagement.Repositories.KietLG.Models;
using SchoolMedicalManagement.Repositories.KietLG;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolMedicalManagement.Services.KietLG
{
    public class SystemUserAccountService
    {
        private readonly SystemUserAccountRepository _systemUserAccountRepository;
        public SystemUserAccountService()
        {
            _systemUserAccountRepository = new SystemUserAccountRepository();
        }
        public async Task<SystemUserAccount?> GetUserAccountAsync(string userName, string password)
        {
            return await _systemUserAccountRepository.GetUserAccountAsync(userName, password);
        }
    }
}
