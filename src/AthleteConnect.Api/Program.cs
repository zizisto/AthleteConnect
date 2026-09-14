using AthleteConnect.Api.Middleware;
using AthleteConnect.API.Middleware;
using AthleteConnect.Application.Interfaces.Repositories;
using AthleteConnect.Application.Interfaces.SystemServices;
using AthleteConnect.Application.Services;
using AthleteConnect.Infrastructure.Extensions;
using AthleteConnect.Infrastructure.Identity;
using AthleteConnect.Infrastructure.Persistence;
using AthleteConnect.Infrastructure.Repository;
using AthleteConnect.Infrastructure.Repository.Messaging;
using AthleteConnect.Infrastructure.Services.HealthChecks;
using AthleteConnect.Infrastructure.Services.Notification;
using AthleteConnect.Infrastructure.Services.System;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Infrastructure (EF + Identity + JWT services)
builder.Services.AddInfrastructure(builder.Configuration);


// Identity registration (this adds the Identity.Application scheme)
builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();


// Authentication (JWT Bearer for API)
var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName);
var jwtKey = Encoding.UTF8.GetBytes(jwtSection["Key"]!);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(jwtKey)
        };

        // Enable auth over SignalR
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) &&
                    (path.StartsWithSegments("/hubs/chat") || path.StartsWithSegments("/hubs/notifications")))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddAuthorizationBuilder()
    .AddPolicy("RequireRecruiter", p => p.RequireRole("Recruiter"))
    .AddPolicy("RequireAthlete", p => p.RequireRole("StudentAthlete"))
    .AddPolicy("HealthCheckAccess", policy => policy.RequireRole("Admin"));


builder.Services.AddControllers();
builder.Services.AddSignalR();

// Swagger with JWT support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "AthleteConnect API", Version = "v1" });
    var jwtScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT Bearer token only (without 'Bearer ')"
    };
    c.AddSecurityDefinition("Bearer", jwtScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtScheme, Array.Empty<string>() }
    });
});

builder.Services.AddHostedService<AthleteConnect.Api.Workers.GeofenceWorker>();

// Register AppDbContext and other dependencies as needed


builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IMessageService, MessageService>();

//// Choose one of the notification services:
//builder.Services.AddScoped<INotificationService, SmtpNotificationService>();
// OR for testing:
builder.Services.AddScoped<INotificationService, MockSmsNotificationService>();

builder.Services.AddLogging();

builder.Services.AddHealthChecks()
    .AddCheck<SmtpHealthCheck>("SMTP")
    .AddCheck<MockSmsHealthCheck>("Mock SMS");

builder.Services.AddHealthChecksUI(options =>
{
    options.SetEvaluationTimeInSeconds(3600); // check every 30s
    options.MaximumHistoryEntriesPerEndpoint(3600);
    options.AddHealthCheckEndpoint("AthleteConnect API", "/health");
})
.AddInMemoryStorage();

// Register the custom health check publisher
builder.Services.AddSingleton<IHealthCheckPublisher, HealthCheckEmailPublisher>();

builder.Services.Configure<HealthCheckPublisherOptions>(options =>
{
    options.Delay = TimeSpan.FromSeconds(60); // Initial delay
    options.Period = TimeSpan.FromSeconds(3600); // Frequency
});

var app = builder.Build();

// Auto-migrate (dev only)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}
// Seed Identity (roles + admin user)
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider);
}
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Pipeline
// Add this inside the Program.cs file, in the method where you configure the HTTP request pipeline (usually after app creation and before app.Run())

app.UseGlobalExceptionHandler();
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<AthleteConnect.Api.Hubs.ChatHub>("/hubs/chat");
app.MapHub<AthleteConnect.Api.Hubs.NotificationsHub>("/hubs/notifications");

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
});



app.MapHealthChecksUI(options =>
{
    options.UIPath = "/health-ui";
}).RequireAuthorization("HealthCheckAccess");



app.Run();
