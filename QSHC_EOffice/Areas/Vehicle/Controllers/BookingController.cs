using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.Vehicle;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Data;
using Microsoft.EntityFrameworkCore;

namespace QSHC_EOffice.Areas.Vehicle.Controllers;

[Area("Vehicle")]
[Authorize]
public class BookingController : Controller
{
    private readonly IVehicleBookingService _bookingService;
    private readonly IVehicleService _vehicleService;
    private readonly IDriverService _driverService;
    private readonly ApplicationDbContext _context;

    public BookingController(
        IVehicleBookingService bookingService,
        IVehicleService vehicleService,
        IDriverService driverService,
        ApplicationDbContext context)
    {
        _bookingService = bookingService;
        _vehicleService = vehicleService;
        _driverService = driverService;
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "Unknown";
    private string GetUserName() => User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Unknown";

    // Calendar is now the default page
    public async Task<IActionResult> Index(string? searchTerm, int? vehicleId, int? statusId, DateTime? dateFrom, DateTime? dateTo)
    {
        // If no filters are applied, redirect to Calendar as default
        if (string.IsNullOrEmpty(searchTerm) && !vehicleId.HasValue && !statusId.HasValue && !dateFrom.HasValue && !dateTo.HasValue)
        {
            return RedirectToAction(nameof(Calendar));
        }
        
        var bookings = await _bookingService.GetAllAsync(searchTerm, vehicleId, statusId, dateFrom, dateTo);

        var viewModel = new VehicleBookingIndexViewModel
        {
            Bookings = bookings,
            SearchTerm = searchTerm,
            VehicleFilter = vehicleId,
            StatusFilter = statusId,
            DateFrom = dateFrom,
            DateTo = dateTo,
            Vehicles = new SelectList(
                await _vehicleService.GetAllAsync(),
                "Id", "LicensePlate"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.BOOKING_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Calendar(int? vehicleId)
    {
        var vehicles = await _vehicleService.GetAllAsync();
        var events = await _bookingService.GetCalendarEventsAsync(vehicleId);

        var viewModel = new VehicleBookingCalendarViewModel
        {
            Events = events,
            Vehicles = vehicles,
            SelectedVehicleId = vehicleId
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> GetCalendarEvents(int? vehicleId, DateTime? start, DateTime? end)
    {
        var events = await _bookingService.GetCalendarEventsAsync(vehicleId, start, end);
        return Json(events);
    }

    public async Task<IActionResult> MyBookings()
    {
        var userId = GetUserId();
        var bookings = await _bookingService.GetMyBookingsAsync(userId);
        return View(bookings);
    }

    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
            return NotFound();

        return View(booking);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new VehicleBookingFormViewModel
        {
            CreateDto = new CreateVehicleBookingDto
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today,
                StartTime = new TimeSpan(8, 0, 0),
                EndTime = new TimeSpan(17, 0, 0)
            },
            Vehicles = new SelectList(
                await _vehicleService.GetAllAsync(),
                "Id", "LicensePlate"),
            Drivers = new SelectList(
                await _driverService.GetAllAsync(),
                "Id", "FullName"),
            TripPurposes = new SelectList(
                await GetReferenceValues(ReferenceCategories.TRIP_PURPOSE),
                "Id", "NameTH"),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleBookingFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        if (!await _bookingService.IsVehicleAvailableAsync(
            viewModel.CreateDto.VehicleId,
            viewModel.CreateDto.StartDate,
            viewModel.CreateDto.EndDate))
        {
            ModelState.AddModelError("", "รถคันนี้ไม่ว่างในช่วงเวลาที่เลือก");
        }

        if (ModelState.IsValid)
        {
            await _bookingService.CreateAsync(viewModel.CreateDto, GetUserId(), GetUserName());
            TempData["Success"] = "จองรถสำเร็จ";
            return RedirectToAction(nameof(MyBookings));
        }

        viewModel.Vehicles = new SelectList(
            await _vehicleService.GetAllAsync(),
            "Id", "LicensePlate", viewModel.CreateDto.VehicleId);
        viewModel.Drivers = new SelectList(
            await _driverService.GetAllAsync(),
            "Id", "FullName", viewModel.CreateDto.DriverId);
        viewModel.TripPurposes = new SelectList(
            await GetReferenceValues(ReferenceCategories.TRIP_PURPOSE),
            "Id", "NameTH", viewModel.CreateDto.TripPurposeId);

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
            return NotFound();

        var viewModel = new VehicleBookingFormViewModel
        {
            UpdateDto = new UpdateVehicleBookingDto
            {
                Id = booking.Id,
                VehicleId = booking.VehicleId,
                DriverId = booking.DriverId,
                TripPurposeId = booking.TripPurposeId,
                TripDescription = booking.TripDescription,
                Destination = booking.Destination,
                StartDate = booking.StartDate,
                StartTime = booking.StartTime,
                EndDate = booking.EndDate,
                EndTime = booking.EndTime,
                PassengerCount = booking.PassengerCount,
                PassengerList = booking.PassengerList,
                Department = booking.Department,
                ContactPhone = booking.ContactPhone,
                Remarks = booking.Remarks
            },
            Vehicles = new SelectList(
                await _vehicleService.GetAllAsync(),
                "Id", "LicensePlate", booking.VehicleId),
            Drivers = new SelectList(
                await _driverService.GetAllAsync(),
                "Id", "FullName", booking.DriverId),
            TripPurposes = new SelectList(
                await GetReferenceValues(ReferenceCategories.TRIP_PURPOSE),
                "Id", "NameTH", booking.TripPurposeId),
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VehicleBookingFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (!await _bookingService.IsVehicleAvailableAsync(
            viewModel.UpdateDto.VehicleId,
            viewModel.UpdateDto.StartDate,
            viewModel.UpdateDto.EndDate,
            viewModel.UpdateDto.Id))
        {
            ModelState.AddModelError("", "รถคันนี้ไม่ว่างในช่วงเวลาที่เลือก");
        }

        if (ModelState.IsValid)
        {
            await _bookingService.UpdateAsync(viewModel.UpdateDto, GetUserName());
            TempData["Success"] = "แก้ไขการจองสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Vehicles = new SelectList(
            await _vehicleService.GetAllAsync(),
            "Id", "LicensePlate", viewModel.UpdateDto.VehicleId);
        viewModel.Drivers = new SelectList(
            await _driverService.GetAllAsync(),
            "Id", "FullName", viewModel.UpdateDto.DriverId);
        viewModel.TripPurposes = new SelectList(
            await GetReferenceValues(ReferenceCategories.TRIP_PURPOSE),
            "Id", "NameTH", viewModel.UpdateDto.TripPurposeId);
        viewModel.IsEdit = true;

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        await _bookingService.CancelAsync(id, GetUserName());
        TempData["Success"] = "ยกเลิกการจองสำเร็จ";
        return RedirectToAction(nameof(MyBookings));
    }

    [Authorize(Roles = "Admin,Approver")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, bool isApproved, string? rejectionReason)
    {
        await _bookingService.ApproveAsync(id, isApproved, rejectionReason, GetUserId(), GetUserName());
        TempData["Success"] = isApproved ? "อนุมัติการจองสำเร็จ" : "ปฏิเสธการจองสำเร็จ";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> StartTrip(int id, decimal startMileage)
    {
        await _bookingService.StartTripAsync(id, startMileage, GetUserName());
        TempData["Success"] = "เริ่มเดินทางสำเร็จ";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteTrip(CompleteVehicleBookingDto dto)
    {
        await _bookingService.CompleteTripAsync(dto, GetUserName());
        TempData["Success"] = "สิ้นสุดการเดินทางสำเร็จ";
        return RedirectToAction(nameof(Details), new { id = dto.Id });
    }

    private async Task<List<dynamic>> GetReferenceValues(string category)
    {
        return await _context.ReferenceValues
            .Where(r => r.Category == category && r.IsActive)
            .OrderBy(r => r.DisplayOrder)
            .Select(r => new { r.Id, r.NameTH })
            .ToListAsync<dynamic>();
    }
}
