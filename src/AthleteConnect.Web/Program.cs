using AthleteConnect.Application.Handlers.ContactMessageHandlers;
using AthleteConnect.Application.Interfaces.Contacts;
using AthleteConnect.Application.Interfaces.Recaptcha;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Services.AthleteConnect.Application.Services;
using AthleteConnect.Application.Services.Contacts;
using AthleteConnect.Infrastructure.Adapters;
using AthleteConnect.Infrastructure.Email;
using AthleteConnect.Infrastructure.Extensions;
using AthleteConnect.Infrastructure.Identity;
using AthleteConnect.Infrastructure.Persistence;
using AthleteConnect.Infrastructure.Repository.Contacts;
using AthleteConnect.Infrastructure.Services.Notification;
using AthleteConnect.Infrastructure.Services.System;
using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
using reCAPTCHA.AspNetCore;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Reuse Infrastructure setup (DbContext + Identity)
builder.Services.AddInfrastructure(builder.Configuration);

// Register Identity for IdentityUser
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true; // Require email confirmation for login
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// Configure cookie options for Identity.Application scheme
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// Authorization, controllers, Razor Pages, etc.
builder.Services.AddAuthorization();
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); // Identity UI will live here

builder.Services.AddRateLimiter(options =>
{
    options.AddPolicy("RegisterPolicy", context =>
        RateLimitPartition.GetFixedWindowLimiter("Register", _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 5,
            Window = TimeSpan.FromMinutes(1),
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 2
        }));
});


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();


builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<INotificationService, SmtpNotificationService>(); // or MockSmsNotificationService


builder.Services.AddScoped<IContactService, ContactService>();

builder.Services.AddScoped<IContactMessageRepository, ContactMessageRepository>();

builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<Microsoft.AspNetCore.Identity.UI.Services.IEmailSender, IdentityEmailSenderAdapter>();

builder.Services.AddScoped<ValidationHandler>();
builder.Services.AddScoped<PersistenceHandler>();
builder.Services.AddScoped<EmailHandler>();

builder.Services.AddScoped<IContactHandler>(provider =>
{
    var validation = provider.GetRequiredService<ValidationHandler>();
    var persistence = provider.GetRequiredService<PersistenceHandler>();
    var email = provider.GetRequiredService<EmailHandler>();

    validation.SetNext(persistence).SetNext(email);

    return validation;
});
builder.Services.AddSingleton<IRecaptchaExtension, RecaptchaExtension>();

var secretKey = builder.Configuration.GetValue<string>("GoogleRecaptcha:SecretKey");
var siteKey = builder.Configuration.GetValue<string>("GoogleRecaptcha:SiteKey");

builder.Services.AddRecaptcha(options =>
{
    options.SecretKey = secretKey;
    options.SiteKey = siteKey;
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// MVC Areas for Athlete and Recruiter
app.MapAreaControllerRoute(
    name: "athlete_area",
    areaName: "Athlete",
    pattern: "Athlete/{controller=Dashboard}/{action=Index}/{id?}");

app.MapAreaControllerRoute(
    name: "recruiter_area",
    areaName: "Recruiter",
    pattern: "Recruiter/{controller=Dashboard}/{action=Index}/{id?}");

// Default MVC + Razor Pages (for /Account/*)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
