using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using LearnLift.Data;
using LearnLift.Middleware;
using LearnLift.Services;

var builder = WebApplication.CreateBuilder(args);

// Unit III: Register MVC Controllers with Views
builder.Services.AddControllersWithViews();

// Unit IV: Register Entity Framework Core with SQL Server (Code First)
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Unit IV: Dependency Injection registration with appropriate service lifetimes
// Scoped: PerformanceAnalyzer uses AppDbContext (which is Scoped per HTTP request).
builder.Services.AddScoped<IPerformanceAnalyzer, PerformanceAnalyzer>();
// Scoped: ReportService uses AppDbContext for SQL views, CSV export, and file import.
builder.Services.AddScoped<IReportService, ReportService>();
// Transient: PlanRecommender is lightweight and stateless rule logic.
builder.Services.AddTransient<IPlanRecommender, PlanRecommender>();

// Unit III: Session State Management
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Unit IV: Cookie Authentication & Role-Based Authorization
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        // Return 401/403 JSON codes for /api requests instead of redirecting to HTML login
        options.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }
            ctx.Response.Redirect(ctx.RedirectUri);
            return Task.CompletedTask;
        };
    });

// Deployment: Support reverse-proxy headers (Azure App Service, Nginx, IIS)
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

// Apply EF Core migrations (when Database:AutoMigrate is true) and seed initial data synchronously
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    bool autoMigrate = app.Configuration.GetValue<bool>("Database:AutoMigrate", true);
    if (autoMigrate)
    {
        db.Database.Migrate();
    }
    DbSeeder.Seed(db, app.Configuration);
}

// Unit IV: Middleware Pipeline Order Matters!
// 1. ForwardedHeaders first so scheme/IP are known behind reverse proxies.
app.UseForwardedHeaders();

// 2. Custom Exception Handling + Built-in Production ExceptionHandler/HSTS wrap downstream middleware.
app.UseMiddleware<ExceptionHandlingMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// 3. Custom Request Logging middleware wraps routing/controllers to measure total duration & final status.
app.UseMiddleware<RequestLoggingMiddleware>();

// 4. Redirect HTTP to HTTPS and serve static files before routing/session/auth.
app.UseHttpsRedirection();
app.UseStaticFiles();

// 5. Routing -> Session -> Authentication -> Authorization (AuthN must precede AuthZ).
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Unit VI: Convention-based routing for MVC controllers (and Attribute routing for API controllers)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
