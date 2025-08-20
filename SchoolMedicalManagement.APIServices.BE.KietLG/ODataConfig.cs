using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using SchoolMedicalManagement.Repositories.KietLG.Models;

namespace SchoolMedicalManagement.APIServices.BE.KietLG
{
    public static class ODataConfig
    {
        public static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();

            // Khai báo entity cha
            var incidentReports = builder.EntitySet<MedicalIncidentReportKietLg>("MedicalIncidentReportKietLgsOData");

            // Khai báo entity liên kết
            builder.EntitySet<IncidentTypeKietLg>("IncidentTypeKietLgs");

            return builder.GetEdmModel();
        }
    }
}