using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SIGA_PROJECT_MANAGEMENT.Constants;
using SIGA_PROJECT_MANAGEMENT.Data;
using SIGA_PROJECT_MANAGEMENT.Models;
using SIGA_PROJECT_MANAGEMENT.Repositories.Interfaces;
using SIGA_PROJECT_MANAGEMENT.Repositories.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Optional: configure password rules if needed
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Register custom services
builder.Services.AddScoped<IFileUpload, FileUploadService>();
builder.Services.AddScoped<IOrganization, OrganizationService>();
builder.Services.AddScoped<ITeamMember,TeamMemberService>();
builder.Services.AddScoped<IProject, ProjectService>();
builder.Services.AddScoped<ITeam, TeamService>();
builder.Services.Configure<StripeSettings>(
    builder.Configuration.GetSection("Stripe"));

// Configure login & access denied paths
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Home/Index";               // Redirect unauthenticated users
    options.AccessDeniedPath = "/Account/AccessDenied"; // Redirect unauthorized users
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(1);
});

var app = builder.Build();

// Seed roles (Admin, Manager, Developer, Tester, User)


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(); // ? Ensure static files like CSS/JS load correctly

app.UseRouting();

app.UseAuthentication(); // ? Must come before Authorization
app.UseAuthorization();

// Default route
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();
