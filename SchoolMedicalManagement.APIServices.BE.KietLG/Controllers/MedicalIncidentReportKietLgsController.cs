using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using SchoolMedicalManagement.Services.KietLG;
using Microsoft.AspNetCore.OData.Query;
using SchoolMedicalManagement.Repositories.KietLG.DBContext;

namespace SchoolMedicalManagement.APIServices.BE.KietLG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicalIncidentReportKietLgsController : ControllerBase
    {
        private readonly IMedicalIncidentReportKietLgService _service;
        public MedicalIncidentReportKietLgsController(IMedicalIncidentReportKietLgService service)
        {
            _service = service;
        }
        // GET: api/<MedicalIncidentReportKietLgsController>
        [Authorize(Roles = "1 ,2")]
        [HttpGet]
        public async Task<IEnumerable<MedicalIncidentReportKietLg>> Get()
        {
            return await _service.GetAllAsync();
        }

        // GET api/<MedicalIncidentReportKietLgsController>/5
        [Authorize(Roles = "1 ,2")]
        [HttpGet("{id}")]
        public async Task<MedicalIncidentReportKietLg> GetById(int id)
        {
            return await _service.GetByIdAsync(id);
        }

        // POST api/<MedicalIncidentReportKietLgsController>
        [Authorize(Roles = "1 ,2")]
        [HttpPost]
        public async Task<int> Post([FromBody] MedicalIncidentReportKietLg medical)
        {
            if (ModelState.IsValid == false)
            {
                return 0;
            }
            return await _service.CreateAsync(medical);
        }


        // PUT api/<MedicalIncidentReportKietLgsController>/5
        [Authorize(Roles = "1 ,2")]
        [HttpPut]
        public async Task<int> Put(MedicalIncidentReportKietLg medical)
        {
            if (ModelState.IsValid == false)
            {
                return 0;
            }
            return await _service.UpdateAsync(medical);
        }


        // DELETE api/<MedicalIncidentReportKietLgsController>/5
        [Authorize(Roles = "1, 2")]
        [HttpDelete("{id}")]
        public async Task<bool> Delete(int id)
        {
            var medical = await _service.GetByIdAsync(id);
            if (medical == null)
            {
                return false;
            }
            return await _service.RemoveAsync(id);
        }
        // GET api/<MedicalIncidentReportKietLgsController>/search/5
        [Authorize(Roles = "1,2")]
        [HttpGet("{id:int?}/{severityLevel:int?}/{studentName}/{doctorInCharge}/{incidentDate:datetime?}/{isHospitalized:bool?}/{reportedBy}/{incidentTypeId:int?}/{currentPage:int}/{pageSize:int}")]
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> Search(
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
            return await _service.SearchAllWithPagingAsync(
                id, severityLevel, studentName, doctorInCharge, incidentDate, isHospitalized, reportedBy, incidentTypeId, currentPage, pageSize
            );
        }
        [Authorize(Roles = "1 ,2")]
        [HttpGet("paging/{currentPage}/{pageSize}")]
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> GetAllWithPaging(int currentPage, int pageSize)
        {
            return await _service.GetAllWithPagingAsync(currentPage, pageSize);
        }

        [HttpPost("Search")]
        [Authorize(Roles = "1 ,2")]
        public async Task<PaginationResult<List<MedicalIncidentReportKietLg>>> Search(
     SearchMedicalIncidentReportKietLgRequest searchRequest)
        {
            return await _service.SearchAllWithPagingAsync(searchRequest);
        }
        // GET: api/MedicalIncidentReportKietLgs/odata
        [Authorize(Roles = "1,2")]
        [EnableQuery]
        [HttpGet("odata")]
        public IActionResult GetOData([FromServices] SU25_PRN231_SE1723_G4_SchoolMedicalManagementContext context)
        {
            return Ok(context.MedicalIncidentReportKietLgs.AsQueryable());
        }
    }
}
