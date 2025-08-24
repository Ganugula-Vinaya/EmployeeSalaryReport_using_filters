using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeSalaryReport.Filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            var problem = new ProblemDetails
            {
                Title = "An error occurred while processing your request.",
                Detail = "Please try again later.",
                Status = 500,
                Instance = context.HttpContext.Request.Path

            };
            context.Result = new ObjectResult(problem)
            {
                StatusCode = problem.Status
            };
            context.ExceptionHandled = true;
        }
    }
}