using Microsoft.AspNetCore.Authentication.Cookies;
using AWE.DAL;
using AWE.AgentWeb.Services;

var builder = WebApplication.CreateBuilder(args);

// Initialize database connection from configuration
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
DBConnection.SetConnectionString(connectionString);

// Add services to the container.
builder.Services.AddRazorPages();

// Add Login Attempt Service for rate limiting
builder.Services.AddSingleton<LoginAttemptService>();

// Add Image Upload Service
builder.Services.AddScoped<ImageUploadService>();

// Add Cached Product Service for performance optimization
builder.Services.AddScoped<CachedProductService>();

// Determine cookie security based on environment
var cookieSecurePolicy = builder.Environment.IsDevelopment() 
    ? CookieSecurePolicy.SameAsRequest 
    : CookieSecurePolicy.Always;

// Configure Authentication with secure cookie settings
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Admin/Login";
        options.LogoutPath = "/Admin/Logout";
        options.AccessDeniedPath = "/Admin/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.Name = "AWE.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = cookieSecurePolicy;
        options.Cookie.SameSite = SameSiteMode.Lax;
        
        // Custom redirect for different portals
        options.Events.OnRedirectToLogin = context =>
        {
            var path = context.Request.Path;
            if (path.StartsWithSegments("/Admin"))
            {
                context.Response.Redirect("/Admin/Login");
            }
            else if (path.StartsWithSegments("/Shop"))
            {
                context.Response.Redirect("/Shop/CustomerLogin");
            }
            else
            {
                context.Response.Redirect("/");
            }
            return Task.CompletedTask;
        };
    });

// Add Memory Cache for performance
builder.Services.AddMemoryCache();

// Add Session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = cookieSecurePolicy;
});

// Add Antiforgery with secure settings
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.SecurePolicy = cookieSecurePolicy;
    options.Cookie.HttpOnly = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// Custom error pages
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
