using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
namespace EmployeeSalaryReport.Filters
{
    public class LoggingActionFilter : IAsyncActionFilter
    {
        private readonly ILogger<LoggingActionFilter> _logger;
        public LoggingActionFilter(ILogger<LoggingActionFilter> logger)
        {
            _logger = logger;
        }

        // step 1 Input validation we are doing
        //step 2 Start Measuring Time and Logging
        // step 3. End Measuring Time and Logging
        // step 4. Log Result.
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Simple input guard
            if (context.ActionArguments.TryGetValue("id", out var val) &&
                val is int id && id <= 0)// checing int and some validation of end conditions.
            {
                context.Result = new BadRequestObjectResult("Order id must be > 0.");
                return;
            }
            Console.WriteLine($"Checking OnActionExecutionAsync order id :{val}");

            var sw = Stopwatch.StartNew();
            _logger.LogInformation("Action start: {Action}", context.ActionDescriptor.DisplayName);
            var executed = await next();
            sw.Stop();
            _logger.LogInformation("Action end: {Action} in {Ms}ms", context.ActionDescriptor.DisplayName, sw.ElapsedMilliseconds);
        }


        public void OnActionExecuted(ActionExecutedContext context)
        {
            Console.WriteLine($"Action {context.ActionDescriptor.DisplayName} has executed.");
        }
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Console.WriteLine($"Action {context.ActionDescriptor.DisplayName} is executing.");
        }
        
        
        
    }
}