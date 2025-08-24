using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;

namespace EmployeeSalaryReport.Filters
{
    // Your ResourceFilter is implementing custom caching logic using IMemoryCache.
    // Before action executes → It checks cache, and if found, returns cached data (skipping execution).
    // After action executes → It stores the result in cache for 20 seconds.
    public class ResourceFilter : IResourceFilter
    {
        private readonly IMemoryCache _cache;
        public ResourceFilter(IMemoryCache cache) => _cache = cache;
        public void OnResourceExecuting(ResourceExecutingContext context)
        {
            var key = context.HttpContext.Request.Path.ToString();
            if (_cache.TryGetValue<string>(key, out var cached))//in this we are storing data before the action executes
                context.Result = new ContentResult { Content = cached, ContentType = "text/plain" };
        }

        public void OnResourceExecuted(ResourceExecutedContext context)
        {
            var key = context.HttpContext.Request.Path.ToString();
            if (context.Result is ContentResult cr)
                _cache.Set(key, cr.Content!, TimeSpan.FromSeconds(20));// we are caching the data after the action executes. also the time 
        }



    }
}