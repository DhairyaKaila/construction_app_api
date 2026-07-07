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
    // In production (Render/Docker), ASPNETCORE_URLS is set in Dockerfile
    // In development, use default ports for local testing
    builder.WebHost.ConfigureKestrel(options =>
    {
        if (builder.Environment.IsDevelopment())
        {
            // Development: Use both HTTP and HTTPS
            options.ListenAnyIP(5250); // HTTP on all interfaces
            options.ListenAnyIP(7124, configure => configure.UseHttps()); // HTTPS on all interfaces
        }
        // Production: ASPNETCORE_URLS is set in Dockerfile (http://+:8080), no manual configuration needed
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
    // Enable Swagger in both Development and Production
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Construction Management API v1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });

    app.UseMiddleware<GlobalExceptionHandler>();

    // HTTPS redirection is disabled for Render
    // Render handles SSL at the load balancer level
    // The app listens on HTTP internally on the PORT provided by Render

    app.UseCors("AllowAll");

    // Configure static files for serving uploaded images
    // In Docker, these directories will be mounted as volumes
    var wwwrootPath = Path.Combine(builder.Environment.ContentRootPath, "wwwroot");
    var uploadsPath = Path.Combine(builder.Environment.ContentRootPath, "uploads");
    var logsPath = Path.Combine(builder.Environment.ContentRootPath, "logs");

    // Ensure directories exist
    Directory.CreateDirectory(wwwrootPath);
    Directory.CreateDirectory(uploadsPath);
    Directory.CreateDirectory(logsPath);

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(wwwrootPath),
        RequestPath = ""
    });

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();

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
