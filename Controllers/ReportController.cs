using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EmployeeSalaryReport.Models;
using EmployeeSalaryReport.Filters;

namespace EmployeeSalaryReport.Controllers
{
    [Route("report")]
    public class ReportController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet("salary")]
        [ServiceFilter(typeof(AuthorizationFilter))]
        public IActionResult Salary()
        {
            // Logic to generate the report
            return Content("confidential Salary Report generated successfully.");
        }


    }
}