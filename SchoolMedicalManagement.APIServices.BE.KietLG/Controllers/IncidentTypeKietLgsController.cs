using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using SchoolMedicalManagement.Services.KietLG;

namespace SchoolMedicalManagement.APIServices.BE.KietLG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IncidentTypeKietLgsController : ControllerBase
    {
        private readonly IncidentTypeKietLgService _service;
        public IncidentTypeKietLgsController(IncidentTypeKietLgService service)
        {
            _service = service;
        }
        [HttpGet]
        [ActionName("GetAll")]
        public async Task<IActionResult> Get()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }
        [HttpPost]
        [ActionName("Create")]
        public async Task<IActionResult> Post([FromBody] IncidentTypeKietLg model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Name))
            {
                return BadRequest("Invalid data.");
            }

            var result = await _service.CreateAsync(model);
            return Ok(result);
        }
        [HttpGet("{id}")]
        [ActionName("GetById")]
        public async Task<IActionResult> Get(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] IncidentTypeKietLg model)
        {
            if (model == null || id != model.IncidentTypeKietLgid)
            {
                return BadRequest("Invalid data.");
            }

            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
                return NotFound("Item not found.");

            var result = await _service.UpdateAsync(model);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            if (!result)
                return NotFound("Item not found.");

            return Ok("Deleted successfully.");
        }
    }
}
