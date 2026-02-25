using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Entities;

namespace QSHC_EOffice.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class SettingController : Controller
{
    private readonly ApplicationDbContext _context;

    public SettingController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Get statistics
        var viewModel = new SystemSettingViewModel
        {
            TotalUsers = await _context.Users.CountAsync(),
            TotalRoles = await _context.Roles.CountAsync(),
            TotalReferenceValues = await _context.ReferenceValues.CountAsync(),
            TotalRooms = await _context.Rooms.CountAsync(),
            TotalVehicles = await _context.Vehicles.CountAsync(),
            TotalDocuments = await _context.Documents.CountAsync(),
            
            // Get category counts
            ReferenceCategories = await _context.ReferenceValues
                .GroupBy(r => r.Category)
                .Select(g => new CategoryCountDto
                {
                    Category = g.Key,
                    Count = g.Count()
                })
                .OrderBy(c => c.Category)
                .ToListAsync()
        };

        return View(viewModel);
    }

    public async Task<IActionResult> ResetReferenceData()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetReferenceDataConfirmed()
    {
        // This would reset reference data to defaults
        // In production, you might want to be more careful about this
        
        TempData["Warning"] = "ฟังก์ชันนี้ยังไม่เปิดใช้งาน";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> SystemInfo()
    {
        var info = new SystemInfoViewModel
        {
            DotNetVersion = Environment.Version.ToString(),
            OSVersion = Environment.OSVersion.ToString(),
            MachineName = Environment.MachineName,
            ProcessorCount = Environment.ProcessorCount,
            CurrentDirectory = Environment.CurrentDirectory,
            EnvironmentName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production",
            DatabaseConnectionString = MaskConnectionString(_context.Database.GetConnectionString() ?? ""),
            DatabaseProvider = _context.Database.ProviderName ?? ""
        };

        return View(info);
    }

    private string MaskConnectionString(string connectionString)
    {
        // Mask sensitive parts of connection string
        if (string.IsNullOrEmpty(connectionString))
            return "";

        var parts = connectionString.Split(';');
        var masked = parts.Select(p =>
        {
            if (p.StartsWith("Password=", StringComparison.OrdinalIgnoreCase) ||
                p.StartsWith("Pwd=", StringComparison.OrdinalIgnoreCase))
            {
                return p.Split('=')[0] + "=****";
            }
            return p;
        });

        return string.Join(";", masked);
    }
}

public class SystemSettingViewModel
{
    public int TotalUsers { get; set; }
    public int TotalRoles { get; set; }
    public int TotalReferenceValues { get; set; }
    public int TotalRooms { get; set; }
    public int TotalVehicles { get; set; }
    public int TotalDocuments { get; set; }
    public List<CategoryCountDto> ReferenceCategories { get; set; } = new();
}

public class CategoryCountDto
{
    public string Category { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class SystemInfoViewModel
{
    public string DotNetVersion { get; set; } = string.Empty;
    public string OSVersion { get; set; } = string.Empty;
    public string MachineName { get; set; } = string.Empty;
    public int ProcessorCount { get; set; }
    public string CurrentDirectory { get; set; } = string.Empty;
    public string EnvironmentName { get; set; } = string.Empty;
    public string DatabaseConnectionString { get; set; } = string.Empty;
    public string DatabaseProvider { get; set; } = string.Empty;
}
