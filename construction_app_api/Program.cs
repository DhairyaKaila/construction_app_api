using ConstructionManagement.Application.Interfaces;
using ConstructionManagement.Application.Mapping;
using ConstructionManagement.Application.Services;
using ConstructionManagement.Application.Validators;
using ConstructionManagement.Infrastructure.Data;
using ConstructionManagement.Infrastructure.Repositories;
using construction_app_api.Interfaces;
using construction_app_api.Middleware;
using construction_app_api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Text;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Configure Kestrel to listen on all network interfaces
    builder.WebHost.ConfigureKestrel(options =>
    {
        options.ListenAnyIP(5250); // HTTP on all interfaces
        options.ListenAnyIP(7124, configure => configure.UseHttps()); // HTTPS on all interfaces
    });

    // Configure Serilog
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
        .CreateLogger();

    Log.Information("Starting the application");

    // Use Serilog
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services.AddControllers();

    // Configure DbContext
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseMySql(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            new MySqlServerVersion(new Version(8, 0, 33)),
            mySqlOptions => mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(30),
                errorNumbersToAdd: null
            )
        )
    );

    // Register Repository and Unit of Work
    builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
    builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

    // Register Services
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<IConstructionSiteService, ConstructionSiteService>();
    builder.Services.AddScoped<IUnitService, UnitService>();
    builder.Services.AddScoped<IMaterialService, MaterialService>();
    builder.Services.AddScoped<IVendorService, VendorService>();
    builder.Services.AddScoped<IWorkTypeService, WorkTypeService>();
    builder.Services.AddScoped<IMaterialReceiptService, MaterialReceiptService>();
    builder.Services.AddScoped<IMaterialTransferService, MaterialTransferService>();
    builder.Services.AddScoped<IMaterialConsumptionService, MaterialConsumptionService>();
    builder.Services.AddScoped<IVendorPaymentService, VendorPaymentService>();
    builder.Services.AddScoped<IICJService, ICJService>();
    builder.Services.AddScoped<IAttachmentService, AttachmentService>();
    builder.Services.AddScoped<IReportService, ReportService>();
    builder.Services.AddScoped<IUserWiseConstructionSiteService, UserWiseConstructionSiteService>();
    builder.Services.AddScoped<IFileUploadService, FileUploadService>();

    // Configure AutoMapper
    builder.Services.AddAutoMapper(typeof(AutoMapperProfile));

    // Configure FluentValidation
    builder.Services.AddValidatorsFromAssemblyContaining<CreateUserDtoValidator>();

    // Configure JWT Authentication
    var jwtKey = builder.Configuration["Jwt:Key"];
    var jwtIssuer = builder.Configuration["Jwt:Issuer"];
    var jwtAudience = builder.Configuration["Jwt:Audience"];

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!)),
            ClockSkew = TimeSpan.Zero
        };
    });

    builder.Services.AddAuthorization();

    // Configure Swagger with JWT support
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Construction Management API",
            Version = "v1",
            Description = "Construction Material Management System API",
            Contact = new OpenApiContact
            {
                Name = "Construction Management Team"
            }
        });

        // Include XML comments
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            c.IncludeXmlComments(xmlPath);
        }

        // Add JWT Authentication to Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });

    // Configure CORS
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // Register GlobalExceptionHandler as scoped service (required for IMiddleware implementation)
    builder.Services.AddScoped<GlobalExceptionHandler>();

    var app = builder.Build();

    // Configure the HTTP request pipeline
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Construction Management API v1");
            c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
        });
    }

    app.UseMiddleware<GlobalExceptionHandler>();

    // Only use HTTPS redirection in Production (not in Development for Flutter testing)
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    app.UseCors("AllowAll");

    // Configure static files for serving uploaded images
    var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
    if (!Directory.Exists(wwwrootPath))
    {
        Directory.CreateDirectory(wwwrootPath);
    }
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
        RequestPath = ""
    });

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

    // Ensure upload directory exists
    var uploadPath = builder.Configuration["UploadPath"] ?? "uploads";
    if (!Directory.Exists(uploadPath))
    {
        Directory.CreateDirectory(uploadPath);
    }

    Log.Information("Application started successfully");
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application startup failed");
}
finally
{
    Log.CloseAndFlush();
}
