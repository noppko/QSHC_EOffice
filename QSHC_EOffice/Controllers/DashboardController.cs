using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;

namespace QSHC_EOffice.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IDocumentService _documentService;

    public DashboardController(ApplicationDbContext context, IDocumentService documentService)
    {
        _context = context;
        _documentService = documentService;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateTime.Today;
        var thisMonth = new DateTime(today.Year, today.Month, 1);

        var viewModel = new DashboardViewModel
        {
            // Meeting Room Stats
            TotalRooms = await _context.Rooms.CountAsync(r => r.IsActive),
            TodayRoomBookings = await _context.RoomBookings.CountAsync(b => b.BookingDate.Date == today),
            PendingRoomBookings = await _context.RoomBookings.CountAsync(b => b.Status != null && b.Status.Code == "PENDING"),

            // Vehicle Stats
            TotalVehicles = await _context.Vehicles.CountAsync(v => v.IsActive),
            TodayVehicleBookings = await _context.VehicleBookings.CountAsync(b => b.StartDate.Date <= today && b.EndDate.Date >= today),
            PendingVehicleBookings = await _context.VehicleBookings.CountAsync(b => b.Status != null && b.Status.Code == "PENDING"),

            // Document Stats
            DocumentStats = await _documentService.GetDashboardStatsAsync(),

            // Recent Activities
            RecentRoomBookings = await _context.RoomBookings
                .Include(b => b.Room)
                .Include(b => b.Status)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .Select(b => new RecentActivityDto
                {
                    Id = b.Id,
                    Title = b.Subject,
                    Subtitle = b.Room != null ? b.Room.RoomName : "",
                    Status = b.Status != null ? b.Status.NameTH : "",
                    Date = b.CreatedAt,
                    Type = "room"
                })
                .ToListAsync(),

            RecentVehicleBookings = await _context.VehicleBookings
                .Include(b => b.Vehicle)
                .Include(b => b.Status)
                .OrderByDescending(b => b.CreatedAt)
                .Take(5)
                .Select(b => new RecentActivityDto
                {
                    Id = b.Id,
                    Title = b.Destination,
                    Subtitle = b.Vehicle != null ? b.Vehicle.LicensePlate : "",
                    Status = b.Status != null ? b.Status.NameTH : "",
                    Date = b.CreatedAt,
                    Type = "vehicle"
                })
                .ToListAsync(),

            RecentDocuments = await _context.Documents
                .Include(d => d.Status)
                .OrderByDescending(d => d.CreatedAt)
                .Take(5)
                .Select(d => new RecentActivityDto
                {
                    Id = d.Id,
                    Title = d.Subject,
                    Subtitle = d.DocumentNumber,
                    Status = d.Status != null ? d.Status.NameTH : "",
                    Date = d.CreatedAt,
                    Type = d.IsIncoming ? "incoming" : "outgoing"
                })
                .ToListAsync()
        };

        return View(viewModel);
    }
}

public class DashboardViewModel
{
    // Meeting Room
    public int TotalRooms { get; set; }
    public int TodayRoomBookings { get; set; }
    public int PendingRoomBookings { get; set; }

    // Vehicle
    public int TotalVehicles { get; set; }
    public int TodayVehicleBookings { get; set; }
    public int PendingVehicleBookings { get; set; }

    // Document
    public QSHC_EOffice.Application.DTOs.Document.DashboardStatDto DocumentStats { get; set; } = new();

    // Recent Activities
    public List<RecentActivityDto> RecentRoomBookings { get; set; } = new();
    public List<RecentActivityDto> RecentVehicleBookings { get; set; } = new();
    public List<RecentActivityDto> RecentDocuments { get; set; } = new();
}

public class RecentActivityDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
}
