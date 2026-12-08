using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LearnLift.Data;

namespace LearnLift.Controllers
{
    // Unit VI & Deployment: Simple /health endpoint checking app and SQL Server connectivity
    [AllowAnonymous]
    public class HealthController : Controller
    {
        private readonly AppDbContext _context;

        public HealthController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("/health")]
        public IActionResult Index()
        {
            try
            {
                bool canConnect = _context.Database.CanConnect();
                if (!canConnect)
                {
                    return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                    {
                        status = "Unhealthy",
                        database = "Disconnected",
                        utcTime = DateTime.UtcNow
                    });
                }

                return Ok(new
                {
                    status = "Healthy",
                    database = "Connected",
                    utcTime = DateTime.UtcNow
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    status = "Unhealthy",
                    database = "Error",
                    message = ex.Message,
                    utcTime = DateTime.UtcNow
                });
            }
        }
    }
}
