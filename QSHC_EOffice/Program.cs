using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Application.Mappings;
using QSHC_EOffice.Application.Services;
using QSHC_EOffice.Application.Validators;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Interfaces;
using QSHC_EOffice.Infrastructure.Repositories;
using Serilog;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console()
    .WriteTo.File("logs/eoffice-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    Log.Information("Starting QSHC E-Office application");

    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog
    builder.Host.UseSerilog();

    // Add services to the container.
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
    
    builder.Services.AddDatabaseDeveloperPageExceptionFilter();

    // Cookie Authentication Configuration
    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(8);
            options.SlidingExpiration = true;
            options.Cookie.Name = "QSHC_EOffice_Auth";
            options.Cookie.HttpOnly = true;
            options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        });

    builder.Services.AddAuthorization();

    // Add MVC with Areas support
    builder.Services.AddControllersWithViews();

    // AutoMapper
    builder.Services.AddAutoMapper(cfg =>
    {
        cfg.AddProfile<ReferenceValueProfile>();
        cfg.AddProfile<MeetingRoomProfile>();
        cfg.AddProfile<VehicleProfile>();
        cfg.AddProfile<DocumentProfile>();
    });

    // FluentValidation
    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssemblyContaining<CreateReferenceValueValidator>();

    // Repositories
    builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    builder.Services.AddScoped<IReferenceValueRepository, ReferenceValueRepository>();

    // Services - Reference Value
    builder.Services.AddScoped<IReferenceValueService, ReferenceValueService>();

    // Services - Meeting Room
    builder.Services.AddScoped<IRoomService, RoomService>();
    builder.Services.AddScoped<IRoomBookingService, RoomBookingService>();
    builder.Services.AddScoped<IRoomLayoutService, RoomLayoutService>();
    builder.Services.AddScoped<IRoomLayoutSupportService, RoomLayoutSupportService>();
    builder.Services.AddScoped<IEquipmentService, EquipmentService>();
    builder.Services.AddScoped<IBookingEquipmentService, BookingEquipmentService>();
    builder.Services.AddScoped<IRoomEquipmentService, RoomEquipmentService>();

    // Services - Vehicle
    builder.Services.AddScoped<IVehicleService, VehicleService>();
    builder.Services.AddScoped<IDriverService, DriverService>();
    builder.Services.AddScoped<IVehicleBookingService, VehicleBookingService>();

    // Services - Document
    builder.Services.AddScoped<IDocumentService, DocumentService>();

    // HTTP Client for External Auth - Read from configuration
    var authBaseUrl = builder.Configuration["QSHCAuth:BaseUrl"] ?? "https://webappqshc.kku.ac.th/QSHCAuth/";
    var authTimeout = builder.Configuration.GetValue<int>("QSHCAuth:TimeoutSeconds", 30);

    builder.Services.AddHttpClient("QSHCAuth", client =>
    {
        client.BaseAddress = new Uri(authBaseUrl);
        client.DefaultRequestHeaders.Add("Accept", "application/json");
        client.DefaultRequestHeaders.Add("User-Agent", "QSHC-EOffice/1.0");
        client.Timeout = TimeSpan.FromSeconds(authTimeout);
    })
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
    {
        // สำหรับ Development - อนุญาต self-signed certificate
        ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
    });

    // QuestPDF License
    QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseMigrationsEndPoint();
    }
    else
    {
        app.UseExceptionHandler("/Home/Error");
        app.UseHsts();
    }

    app.UseHttpsRedirection();
    app.UseStaticFiles(); // Enable static file serving for fonts with proper MIME types
    app.UseRouting();

    app.UseAuthentication();
    app.UseAuthorization();

    app.MapStaticAssets();

    // Area routes - MUST be before default route
    app.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    // Default route - redirect to Home
    app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}")
        .WithStaticAssets();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
