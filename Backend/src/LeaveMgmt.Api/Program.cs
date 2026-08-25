using System.Text;
using LeaveMgmt.Application.Interfaces;
using LeaveMgmt.Application.Services;
using LeaveMgmt.Domain.Interfaces;
using LeaveMgmt.Infrastructure.Persistence;
using LeaveMgmt.Infrastructure.Persistence.Repositories;
using LeaveMgmt.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ---- Persistence ----
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite("Data Source=LeaveManagementDB.db"));

// ---- Repositories (Infrastructure implements Domain interfaces) ----
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ILeaveTypeRepository, LeaveTypeRepository>();
builder.Services.AddScoped<ILeaveRequestRepository, LeaveRequestRepository>();
builder.Services.AddScoped<ILeaveRequestLogRepository, LeaveRequestLogRepository>();

// ---- Infrastructure implementing Application interfaces ----
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IJwtService, JwtService>();

// ---- Application services (business logic) ----
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();

// ---- API infra ----
builder.Services.AddControllers();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtService.Secret))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAngular", p => p
        .WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod());
});

var app = builder.Build();

// ---- Migrate + seed on startup ----
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();

    var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

    if (!await userRepo.AnyAsync())
    {
        var hash = hasher.Hash("password123");
        await userRepo.AddRangeAsync(new[]
        {
            new LeaveMgmt.Domain.Entities.User { Name = "Sana Khan", Email = "sana@company.com", PasswordHash = hash, Role = "Manager" },
            new LeaveMgmt.Domain.Entities.User { Name = "Ali Raza", Email = "ali@company.com", PasswordHash = hash, Role = "Employee" },
            new LeaveMgmt.Domain.Entities.User { Name = "Bilal Ahmed", Email = "bilal@company.com", PasswordHash = hash, Role = "Employee" },
            new LeaveMgmt.Domain.Entities.User { Name = "Hira Malik", Email = "hira@company.com", PasswordHash = hash, Role = "Employee" }
        });
        Console.WriteLine("Seeded demo users (password: password123)");
    }
}

app.UseMiddleware<LeaveMgmt.Api.Middleware.GlobalExceptionMiddleware>();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
