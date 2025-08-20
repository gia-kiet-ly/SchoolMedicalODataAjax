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
    public class MedicalIncidentReportKietLgService : IMedicalIncidentReportKietLgService
    {
        private readonly MedicalIncidentReportKietLgRepository _repo;
        public MedicalIncidentReportKietLgService() =>

            _repo ??= new MedicalIncidentReportKietLgRepository();


        public async Task<int> CreateAsync(MedicalIncidentReportKietLg medical)
        {
            return await _repo.CreateAsync(medical);
        }

        public Task<List<MedicalIncidentReportKietLg>> GetAllAsync()
        {
            return _repo.GetAllAsync();
        }

        public Task<MedicalIncidentReportKietLg> GetByIdAsync(int id)
        {
            return _repo.GetByIdAsync(id);
        }

        public Task<bool> RemoveAsync(int id)
        {
            var medical = _repo.GetById(id);
            return _repo.RemoveAsync(medical);
        }

        public async Task<List<MedicalIncidentReportKietLg>> SearchAsync(
            int? id,
            int? severityLevel,
            string studentName,
            string doctorInCharge,
            DateTime? incidentDate,
            bool? isHospitalized,
            string reportedBy,
            int? incidentTypeId)
        {
            return await _repo.SearchAsync(
                id, severityLevel, studentName, doctorInCharge, incidentDate, isHospitalized, reportedBy, incidentTypeId
            );
        }

        public async Task<int> UpdateAsync(MedicalIncidentReportKietLg medical)
        {
            return await _repo.UpdateAsync(medical);
        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> GetAllWithPagingAsync(int currentPage, int pageSize)
        {
            return await _repo.GetAllWithPagingAsync(currentPage, pageSize);
        }

        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(
            int? id,
            int? severityLevel,
            string studentName,
            string doctorInCharge,
            DateTime? incidentDate,
            bool? isHospitalized,
            string reportedBy,
            int? incidentTypeId,
            int currentPage,
            int pageSize)
        {
            return await _repo.SearchWithPagingAsync(
                id, severityLevel, studentName, doctorInCharge, incidentDate, isHospitalized, reportedBy, incidentTypeId,
                currentPage, pageSize
            );
        }
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> SearchAllWithPagingAsync(SearchMedicalIncidentReportKietLgRequest searchRequest)
        {
            var result = await _repo.SearchWithPagingAsync(searchRequest);
            return result ?? new PaginationResult<List<MedicalIncidentReportKietLg>>();
        }
    }
}
