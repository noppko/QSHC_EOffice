using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Data;
using Microsoft.EntityFrameworkCore;

namespace QSHC_EOffice.Areas.MeetingRoom.Controllers;

[Area("MeetingRoom")]
[Authorize]
public class BookingController : Controller
{
    private readonly IRoomBookingService _bookingService;
    private readonly IRoomService _roomService;
    private readonly ApplicationDbContext _context;

    public BookingController(
        IRoomBookingService bookingService,
        IRoomService roomService,
        ApplicationDbContext context)
    {
        _bookingService = bookingService;
        _roomService = roomService;
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "Unknown";
    private string GetUserName() => User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Unknown";

    // Calendar is now the default page
    public async Task<IActionResult> Index(string? searchTerm, int? roomId, int? statusId, DateTime? dateFrom, DateTime? dateTo)
    {
        // If no filters are applied, redirect to Calendar as default
        if (string.IsNullOrEmpty(searchTerm) && !roomId.HasValue && !statusId.HasValue && !dateFrom.HasValue && !dateTo.HasValue)
        {
            return RedirectToAction(nameof(Calendar));
        }
        
        var bookings = await _bookingService.GetAllAsync(searchTerm, roomId, statusId, dateFrom, dateTo);

        var viewModel = new BookingIndexViewModel
        {
            Bookings = bookings,
            SearchTerm = searchTerm,
            RoomFilter = roomId,
            StatusFilter = statusId,
            DateFrom = dateFrom,
            DateTo = dateTo,
            Rooms = new SelectList(
                await _roomService.GetAllAsync(),
                "Id", "RoomName"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.BOOKING_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> MyBookings()
    {
        var userId = GetUserId();
        var bookings = await _bookingService.GetMyBookingsAsync(userId);
        return View(bookings);
    }

    public async Task<IActionResult> Calendar(int? roomId)
    {
        var rooms = await _roomService.GetAllAsync();
        var events = await _bookingService.GetCalendarEventsAsync(roomId);

        var viewModel = new BookingCalendarViewModel
        {
            Events = events,
            Rooms = rooms,
            SelectedRoomId = roomId
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> GetCalendarEvents(int? roomId, DateTime? start, DateTime? end)
    {
        var events = await _bookingService.GetCalendarEventsAsync(roomId, start, end);
        return Json(events);
    }

    public async Task<IActionResult> Details(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
            return NotFound();

        return View(booking);
    }

    public async Task<IActionResult> Create(int? roomId, DateTime? date)
    {
        var viewModel = new BookingFormViewModel
        {
            CreateDto = new CreateRoomBookingDto
            {
                RoomId = roomId ?? 0,
                BookingDate = date ?? DateTime.Today,
                StartTime = new TimeSpan(9, 0, 0),
                EndTime = new TimeSpan(10, 0, 0)
            },
            Rooms = new SelectList(
                await _roomService.GetAllAsync(),
                "Id", "RoomName", roomId),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        // Validate time slot
        if (!await _bookingService.IsTimeSlotAvailableAsync(
            viewModel.CreateDto.RoomId,
            viewModel.CreateDto.BookingDate,
            viewModel.CreateDto.StartTime,
            viewModel.CreateDto.EndTime))
        {
            ModelState.AddModelError("", "ช่วงเวลานี้ไม่ว่าง กรุณาเลือกช่วงเวลาอื่น");
        }

        if (ModelState.IsValid)
        {
            await _bookingService.CreateAsync(viewModel.CreateDto, GetUserId(), GetUserName());
            TempData["Success"] = "จองห้องประชุมสำเร็จ";
            return RedirectToAction(nameof(MyBookings));
        }

        viewModel.Rooms = new SelectList(
            await _roomService.GetAllAsync(),
            "Id", "RoomName", viewModel.CreateDto.RoomId);

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
            return NotFound();

        var viewModel = new BookingFormViewModel
        {
            UpdateDto = new UpdateRoomBookingDto
            {
                Id = booking.Id,
                RoomId = booking.RoomId,
                Subject = booking.Subject,
                Description = booking.Description,
                BookingDate = booking.BookingDate,
                StartTime = booking.StartTime,
                EndTime = booking.EndTime,
                AttendeeCount = booking.AttendeeCount,
                Department = booking.Department,
                ContactPhone = booking.ContactPhone,
                Remarks = booking.Remarks
            },
            Rooms = new SelectList(
                await _roomService.GetAllAsync(),
                "Id", "RoomName", booking.RoomId),
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(BookingFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (!await _bookingService.IsTimeSlotAvailableAsync(
            viewModel.UpdateDto.RoomId,
            viewModel.UpdateDto.BookingDate,
            viewModel.UpdateDto.StartTime,
            viewModel.UpdateDto.EndTime,
            viewModel.UpdateDto.Id))
        {
            ModelState.AddModelError("", "ช่วงเวลานี้ไม่ว่าง กรุณาเลือกช่วงเวลาอื่น");
        }

        if (ModelState.IsValid)
        {
            await _bookingService.UpdateAsync(viewModel.UpdateDto, GetUserName());
            TempData["Success"] = "แก้ไขการจองสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Rooms = new SelectList(
            await _roomService.GetAllAsync(),
            "Id", "RoomName", viewModel.UpdateDto.RoomId);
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
    public async Task<IActionResult> Approve(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);
        if (booking == null)
            return NotFound();

        return View(booking);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin,Approver")]
    public async Task<IActionResult> Approve(ApproveBookingDto dto)
    {
        await _bookingService.ApproveAsync(dto, GetUserId(), GetUserName());
        TempData["Success"] = dto.IsApproved ? "อนุมัติการจองสำเร็จ" : "ปฏิเสธการจองสำเร็จ";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> CheckAvailability(int roomId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeId)
    {
        var isAvailable = await _bookingService.IsTimeSlotAvailableAsync(roomId, date, startTime, endTime, excludeId);
        return Json(new { available = isAvailable });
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
