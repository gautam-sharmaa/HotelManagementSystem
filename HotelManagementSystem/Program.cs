using HotelManagementSystem.Data;
using HotelManagementSystem.Data.Seed;
using HotelManagementSystem.Models;
using HotelManagementSystem.Repositories.Implementations;
using HotelManagementSystem.Repositories.Interfaces;
using HotelManagementSystem.Services.Implementations;
using HotelManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();
builder.Services.AddApplicationInsightsTelemetry();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
        );
});

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
})
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentRepository, DepartmentRepository>();

//If need only one UI url allow to access backed apis then this  one perfectly fine.
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AngularPolicy", policy =>
//     {
//         policy.WithOrigins("https://hotelmanagement-ui.blackglacier-1b781875.southindia.azurecontainerapps.io")
//               .AllowAnyHeader()
//               .AllowAnyMethod();
//     });
// });

// If need multiple Urls allowed but with https and suffix conditions:
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AngularPolicy", policy =>
//     {
//         policy.SetIsOriginAllowed(origin =>
//         {
//             if (string.IsNullOrWhiteSpace(origin))
//                 return false;

//             if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri))
//                 return false;

//             // 1. Exact production UI origin
//             if (uri.Scheme == "https" &&
//                 uri.Host.Equals("hotelmanagement-ui.blackglacier-1b781875.southindia.azurecontainerapps.io", StringComparison.OrdinalIgnoreCase))
//             {
//                 return true;
//             }

//             // 2. Controlled ACA revision label pattern (e.g., hotelmanagement-ui---green...)
//             if (uri.Scheme == "https" &&
//                 uri.Host.StartsWith("hotelmanagement-ui---", StringComparison.OrdinalIgnoreCase) &&
//                 uri.Host.EndsWith(".blackglacier-1b781875.southindia.azurecontainerapps.io", StringComparison.OrdinalIgnoreCase))
//             {
//                 return true;
//             }

//             return false;
//         })
//         .AllowAnyHeader()
//         .AllowAnyMethod();
//     });
// });

// No hardcode urls and all setting done by ACA env var level and can add any number of urls with any lable name with Cors__AllowedOrigins__0 like in C# Cors.AllowedOrigins[0]
var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// For Kubernetes AKS 
// builder.Services.AddCors(options =>
// {
//     options.AddPolicy("AngularPolicy", policy =>
//     {
//         policy.WithOrigins("http://20.235.20.48")
//               .AllowAnyHeader()
//               .AllowAnyMethod();
//     });
// });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}
app.UseForwardedHeaders(new ForwardedHeadersOptions
                        {
                            ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
                        });
// ---------------------------------------------------------

app.UseHttpsRedirection();

app.UseCors("AngularPolicy");

app.UseAuthentication();

app.UseAuthorization();

//using (var scope = app.Services.CreateScope())
//{
//    var services = scope.ServiceProvider;

//    await DbSeeder.SeedAsync(services);
//}

app.MapControllers();

app.Run();
