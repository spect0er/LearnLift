using System.Diagnostics;

namespace LearnLift.Middleware
{
    // Unit IV: Custom Middleware for Request Logging using File.AppendAllText
    public class RequestLoggingMiddleware
    {
        private static readonly object _logLock = new object();
        private readonly RequestDelegate _next;
        private readonly string _logDirectory;

        public RequestLoggingMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _logDirectory = configuration["Logging:RequestLogDirectory"] ?? "logs";
        }

        public Task Invoke(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Execute downstream middleware synchronously
                _next(context).GetAwaiter().GetResult();
            }
            finally
            {
                stopwatch.Stop();
                string method = context.Request.Method;
                string path = context.Request.Path.ToString();
                int statusCode = context.Response.StatusCode;
                long elapsedMs = stopwatch.ElapsedMilliseconds;

                string line = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} UTC | {method} {path} | Status: {statusCode} | {elapsedMs} ms{Environment.NewLine}";
                WriteLogLineSafe(line);
            }

            return Task.CompletedTask;
        }

        private void WriteLogLineSafe(string line)
        {
            string fileName = $"requests-{DateTime.UtcNow:yyyyMMdd}.txt";
            lock (_logLock)
            {
                try
                {
                    Directory.CreateDirectory(_logDirectory);
                    string filePath = Path.Combine(_logDirectory, fileName);
                    File.AppendAllText(filePath, line);
                }
                catch
                {
                    // Fall back safely to temp directory if configured log path is not writable on host
                    try
                    {
                        string fallbackPath = Path.Combine(Path.GetTempPath(), fileName);
                        File.AppendAllText(fallbackPath, line);
                    }
                    catch
                    {
                        // Never crash a request due to log disk permissions
                    }
                }
            }
        }
    }
}
