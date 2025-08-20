using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SchoolMedicalManagement.Repositories.KietLG.ModelExtensions;
using SchoolMedicalManagement.Repositories.KietLG.Models;
using System.Net.Http;
using X.PagedList;

namespace SchoolMedicalManagement.MVCWebApp.FE.KietLG.Controllers
{
    public class MedicalIncidentReportKietLgsController : Controller
    {
        private string APIEndPoint = "https://localhost:7061/api/";

        public MedicalIncidentReportKietLgsController() { }

        //SEARCH INDEX
        public async Task<IActionResult> Index(int? id, int? severityLevel, string studentName, string doctorInCharge,
                       DateTime? incidentDate, bool? isHospitalized, string reportedBy,
                       int? incidentTypeId, int? currentPage)
        {
            var searchRequest = new SearchMedicalIncidentReportKietLgRequest()
            {
                CurrentPage = currentPage ?? 1,
                PageSize = 4,
                Id = id,
                SeverityLevel = severityLevel,
                StudentName = studentName,
                DoctorInCharge = doctorInCharge,
                IncidentDate = incidentDate,
                IsHospitalized = isHospitalized,
                ReportedBy = reportedBy,
                IncidentTypeId = incidentTypeId
            };

            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                using (var response = await httpClient.PostAsJsonAsync(APIEndPoint + "MedicalIncidentReportKietLgs/Search", searchRequest))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<PaginationResult<List<MedicalIncidentReportKietLg>>>(content);

                        if (result != null)
                        {
                            return View(result);
                        }
                    }
                }
            }

            // Trường hợp lỗi hoặc null thì trả về đúng kiểu Model
            return View(new PaginationResult<List<MedicalIncidentReportKietLg>>
            {
                Items = new List<MedicalIncidentReportKietLg>(),
                CurrentPage = 1,
                PageSize = 4,
                TotalItems = 0,
                TotalPages = 0
            });
        }

        //CREATE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicalIncidentReportKietLg report)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                    httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                    using (var response = await httpClient.PostAsJsonAsync(APIEndPoint + "MedicalIncidentReportKietLgs", report))
                    {
                        response.EnsureSuccessStatusCode(); // Ném ngoại lệ nếu không thành công
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<int>(content);

                        if (result > 0)
                        {
                            return RedirectToAction(nameof(Index));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log lỗi để debug
                Console.WriteLine($"Error creating incident: {ex.Message}");
                ModelState.AddModelError("", "Có lỗi xảy ra khi tạo bản ghi. Vui lòng thử lại.");
            }

            // Lấy danh sách incident types để hiển thị lại dropdown
            var incidentTypes = await this.GetIncidentTypes();
            ViewData["IncidentTypeKietLgid"] = new SelectList(incidentTypes, "IncidentTypeKietLgid", "Name");
            ModelState.AddModelError("", "Tạo mới thất bại. Vui lòng kiểm tra lại dữ liệu.");
            return View(report);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var incidentTypes = await this.GetIncidentTypes();
            ViewData["IncidentTypeKietLgid"] = new SelectList(incidentTypes, "IncidentTypeKietLgid", "Name");
            return View();
        }

        public async Task<List<IncidentTypeKietLg>> GetIncidentTypes()
        {
            var types = new List<IncidentTypeKietLg>();

            using (var httpClient = new HttpClient())
            {
                #region Add Token to header of Request
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                #endregion

                using (var response = await httpClient.GetAsync(APIEndPoint + "IncidentTypeKietLgs"))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        types = JsonConvert.DeserializeObject<List<IncidentTypeKietLg>>(content);
                    }
                }
            }

            return types;
        }

        //EDIT
        [HttpGet]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            using (var client = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                client.BaseAddress = new Uri(APIEndPoint);

                var response = await client.GetAsync($"MedicalIncidentReportKietLgs/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                var content = await response.Content.ReadAsStringAsync();
                var report = JsonConvert.DeserializeObject<MedicalIncidentReportKietLg>(content);

                var incidentTypes = await this.GetIncidentTypes();
                ViewBag.IncidentTypeKietLgid = new SelectList(incidentTypes, "IncidentTypeKietLgid", "Name", report.IncidentTypeKietLgid);

                return View(report);
            }
        }

        [HttpPost]
        [Authorize(Roles = "1,2")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MedicalIncidentReportKietLg report)
        {
            if (id != report.MedicalIncidentReportKietLgid)
            {
                return NotFound();
            }

            using (var client = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);
                client.BaseAddress = new Uri(APIEndPoint);

                if (ModelState.IsValid)
                {
                    var content = new StringContent(JsonConvert.SerializeObject(report), System.Text.Encoding.UTF8, "application/json");
                    var response = await client.PutAsync($"MedicalIncidentReportKietLgs", content);

                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                }

                var incidentTypes = await this.GetIncidentTypes();
                ViewBag.IncidentTypeKietLgid = new SelectList(incidentTypes, "IncidentTypeKietLgid", "Name", report.IncidentTypeKietLgid);

                return View(report);
            }
        }

        //DELETE
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                using (var response = await httpClient.GetAsync(APIEndPoint + "MedicalIncidentReportKietLgs/" + id))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<MedicalIncidentReportKietLg>(content);

                        if (result != null)
                        {
                            return View(result); // --> Trả về view chứa model
                        }
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "1,2")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                using (var response = await httpClient.DeleteAsync(APIEndPoint + "MedicalIncidentReportKietLgs/" + id))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        return NotFound();
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> IncidentTypeKietLGList()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            using (var httpClient = new HttpClient())
            {
                var tokenString = HttpContext.Request.Cookies.FirstOrDefault(c => c.Key == "TokenString").Value;
                httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + tokenString);

                using (var response = await httpClient.GetAsync(APIEndPoint + "MedicalIncidentReportKietLgs/" + id))
                {
                    if (response.IsSuccessStatusCode)
                    {
                        var content = await response.Content.ReadAsStringAsync();
                        var result = JsonConvert.DeserializeObject<MedicalIncidentReportKietLg>(content);

                        if (result != null)
                        {
                            return View(result);
                        }
                    }
                }
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
