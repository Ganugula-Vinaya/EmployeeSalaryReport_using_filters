using System.Diagnostics;
using Microsoft.AspNetCore.Mvc; 
using Microsoft.AspNetCore.Mvc.Filters;
using EmployeeSalaryReport.Models;
using EmployeeSalaryReport.Filters;

namespace EmployeeSalaryReport.Controllers
{
   
    public class ProductController : Controller
    {
        private readonly ILogger<ProductController> _logger;
        public ProductController(ILogger<ProductController> logger)
        {
            _logger = logger;
        }

        [HttpGet("products/{id:int}")]
        [ServiceFilter(typeof(ResourceFilter))]//applying resource filter
        public IActionResult Get(int id)
        {
            ContentResult contentResult = new ContentResult
            {
                Content = $"Details for product id: {id} fetched at " + DateTime.UtcNow,
                ContentType = "text/plain"
            };
            return contentResult;
        }
    }
}