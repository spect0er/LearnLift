namespace LearnLift.Middleware
{
    // Unit IV: Custom Exception Handling Middleware showing a friendly error page
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public Task Invoke(HttpContext context)
        {
            try
            {
                _next(context).GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception while processing {Path}", context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

                if (context.Request.Path.StartsWithSegments("/api"))
                {
                    context.Response.ContentType = "application/json";
                    string json = "{\"error\":\"An unexpected server error occurred. Please try again.\"}";
                    context.Response.WriteAsync(json).GetAwaiter().GetResult();
                }
                else
                {
                    context.Response.Redirect("/Home/Error");
                }
            }

            return Task.CompletedTask;
        }
    }
}
