using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using SmaratHR.API.Extensions;
using SmaratHR.API.Services;

using SmaratHR.Application.Common.Interfaces;
using SmaratHR.Application.Common.Settings;
using SmaratHR.Application.Features.Authentication.Login;

using SmaratHR.HRManagementSystem.Infrastructure.Services;

using SmaratHR.Infrastructure.Authentication;
using SmaratHR.Infrastructure.Identity;
using SmaratHR.Infrastructure.Persistence;
using SmaratHR.Infrastructure.Persistence.Interceptors;
using SmaratHR.Infrastructure.Persistence.Repositories;
using SmaratHR.Infrastructure.Services;

using System.Text;

namespace SmaratHR;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);


      

        builder.Services.AddHttpContextAccessor();


      

        builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

        builder.Services.AddScoped<ICurrentUser2Service, CurrentUser2Service>();


      

        builder.Services.AddScoped<AuditSaveChangesInterceptor>();



        builder.Services.AddDbContext<ApplicationDbContext>(
            (serviceProvider, options) =>
            {
                var auditInterceptor =
                    serviceProvider
                        .GetRequiredService<AuditSaveChangesInterceptor>();

                options
                    .UseSqlServer(
                        builder.Configuration
                            .GetConnectionString("DefaultConnection"))
                    .AddInterceptors(auditInterceptor);
            });


 

        builder.Services
            .AddIdentity<ApplicationUser, IdentityRole>(
                options =>
                {
                    options.Password.RequiredLength = 8;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;
                    options.Password.RequiredUniqueChars = 1;

                    options.User.RequireUniqueEmail = true;

                    options.Lockout.MaxFailedAccessAttempts = 5;

                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(15);

                    options.Lockout.AllowedForNewUsers = true;
                })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();



        builder.Services.Configure<JwtSettings>(
            builder.Configuration
                .GetSection(JwtSettings.SectionName));

        var jwtSettings = builder.Configuration
            .GetSection(JwtSettings.SectionName)
            .Get<JwtSettings>()!;


        builder.Services
            .AddAuthentication(
                options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
            .AddJwtBearer(
                options =>
                {
                    options.RequireHttpsMetadata = false;

                    options.SaveToken = true;

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,

                            ValidateAudience = true,

                            ValidateLifetime = true,

                            ValidateIssuerSigningKey = true,

                            ValidIssuer = jwtSettings.Issuer,

                            ValidAudience = jwtSettings.Audience,

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Encoding.UTF8.GetBytes(
                                        jwtSettings.Key)),

                            ClockSkew = TimeSpan.Zero
                        };
                });


        builder.Services.AddAuthorization();


        

        builder.Services.AddMediatR(
            cfg =>
            {
                cfg.RegisterServicesFromAssembly(
                    typeof(LoginCommand).Assembly);
            });


   

        builder.Services.AddScoped<
            IJwtTokenGenerator,
            JwtTokenGenerator>();

        builder.Services.AddScoped<
            IIdentityService,
            IdentityService>();

        builder.Services.AddScoped<
            IFileStorageService,
            LocalFileStorageService>();

        builder.Services.AddScoped<
            IPdfService,
            PdfService>();

        builder.Services.AddScoped<
            IExcelService,
            ExcelService>();



        builder.Services.AddScoped<
            IDepartmentRepository,
            DepartmentRepository>();

        builder.Services.AddScoped<
            IPositionRepository,
            PositionRepository>();

        builder.Services.AddScoped<
            IEmployeeRepository,
            EmployeeRepository>();

        builder.Services.AddScoped<
            ILeaveTypeRepository,
            LeaveTypeRepository>();

        builder.Services.AddScoped<
            ILeaveBalanceRepository,
            LeaveBalanceRepository>();

        builder.Services.AddScoped<
            ILeaveRequestRepository,
            LeaveRequestRepository>();

        builder.Services.AddScoped<
            IPublicHolidayRepository,
            PublicHolidayRepository>();

        builder.Services.AddScoped<
            IAttendanceRepository,
            AttendanceRepository>();

        builder.Services.AddScoped<
            IEmployeeSalaryRepository,
            EmployeeSalaryRepository>();

        builder.Services.AddScoped<
            ISalaryStructureRepository,
            SalaryStructureRepository>();

        builder.Services.AddScoped<
            IPayrollRepository,
            PayrollRepository>();

        builder.Services.AddScoped<
            IWorkShiftRepository,
            WorkShiftRepository>();

        builder.Services.AddScoped<
            IUnitOfWork,
            UnitOfWork>();

        builder.Services.AddScoped<
            IAuditLogRepository,
            AuditLogRepository>();


  

        builder.Services.AddControllers();


       

        builder.Services.AddEndpointsApiExplorer();

        builder.Services.AddSwaggerGen(
            options =>
            {
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo
                    {
                        Title = "SmaratHR API",
                        Version = "v1"
                    });


                options.AddSecurityDefinition(
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",

                        Type = SecuritySchemeType.Http,

                        Scheme = "Bearer",

                        BearerFormat = "JWT",

                        In = ParameterLocation.Header,

                        Description =
                            "Enter your JWT Bearer Token."
                    });


                options.AddSecurityRequirement(
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference =
                                    new OpenApiReference
                                    {
                                        Type =
                                            ReferenceType.SecurityScheme,

                                        Id = "Bearer"
                                    }
                            },

                            Array.Empty<string>()
                        }
                    });
            });


        var app = builder.Build();


    

        await IdentitySeeder.SeedAsync(app.Services);



        app.UseGlobalExceptionHandler();


        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();

            app.UseSwaggerUI();
        }


        app.UseHttpsRedirection();


        app.UseStaticFiles();


        app.UseAuthentication();


       
        app.UseAuthorization();


        app.MapControllers();


        app.Run();
    }
}