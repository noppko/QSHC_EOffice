using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Domain.Entities.MeetingRoom;

namespace QSHC_EOffice.Application.Services;

public class RoomBookingService : IRoomBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IBookingEquipmentService _bookingEquipmentService;
    private readonly IEquipmentService _equipmentService;
    private readonly IRoomLayoutService _roomLayoutService;

    public RoomBookingService(
        ApplicationDbContext context, 
        IMapper mapper,
        IBookingEquipmentService bookingEquipmentService,
        IEquipmentService equipmentService,
        IRoomLayoutService roomLayoutService)
    {
        _context = context;
        _mapper = mapper;
        _bookingEquipmentService = bookingEquipmentService;
        _equipmentService = equipmentService;
        _roomLayoutService = roomLayoutService;
    }

    public async Task<List<RoomBookingListDto>> GetAllAsync(string? searchTerm = null, int? roomId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        var query = _context.RoomBookings
            .Include(b => b.Room)
            .Include(b => b.Status)
            .Include(b => b.Layout)
            .Include(b => b.BookingEquipments)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(b => b.BookingNumber.Contains(searchTerm) ||
                                     b.Subject.Contains(searchTerm) ||
                                     b.BookedByName.Contains(searchTerm));
        }

        if (roomId.HasValue)
            query = query.Where(b => b.RoomId == roomId.Value);

        if (statusId.HasValue)
            query = query.Where(b => b.StatusId == statusId.Value);

        if (dateFrom.HasValue)
            query = query.Where(b => b.BookingDate >= dateFrom.Value.Date);

        if (dateTo.HasValue)
            query = query.Where(b => b.BookingDate <= dateTo.Value.Date);

        var bookings = await query.OrderByDescending(b => b.BookingDate)
                                  .ThenBy(b => b.StartTime)
                                  .ToListAsync();

        return bookings.Select(b => new RoomBookingListDto
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            RoomName = b.Room?.RoomName,
            Subject = b.Subject,
            BookingDate = b.BookingDate,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            BookedByName = b.BookedByName,
            Department = b.Department,
            StatusName = b.Status?.NameTH,
            StatusId = b.StatusId,
            LayoutName = b.Layout?.LayoutName,
            EquipmentRequestCount = b.BookingEquipments.Count
        }).ToList();
    }

    public async Task<List<RoomBookingListDto>> GetMyBookingsAsync(string userId)
    {
        var bookings = await _context.RoomBookings
            .Include(b => b.Room)
            .Include(b => b.Status)
            .Include(b => b.Layout)
            .Include(b => b.BookingEquipments)
            .Where(b => b.BookedById == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return bookings.Select(b => new RoomBookingListDto
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            RoomName = b.Room?.RoomName,
            Subject = b.Subject,
            BookingDate = b.BookingDate,
            StartTime = b.StartTime,
            EndTime = b.EndTime,
            BookedByName = b.BookedByName,
            Department = b.Department,
            StatusName = b.Status?.NameTH,
            StatusId = b.StatusId,
            LayoutName = b.Layout?.LayoutName,
            EquipmentRequestCount = b.BookingEquipments.Count
        }).ToList();
    }

    public async Task<RoomBookingDto?> GetByIdAsync(int id)
    {
        var booking = await _context.RoomBookings
            .Include(b => b.Room)
            .Include(b => b.Status)
            .Include(b => b.Layout)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        var dto = new RoomBookingDto
        {
            Id = booking.Id,
            BookingNumber = booking.BookingNumber,
            RoomId = booking.RoomId,
            RoomName = booking.Room?.RoomName,
            LayoutId = booking.LayoutId,
            LayoutName = booking.Layout?.LayoutName,
            Subject = booking.Subject,
            Description = booking.Description,
            BookingDate = booking.BookingDate,
            StartTime = booking.StartTime,
            EndTime = booking.EndTime,
            AttendeeCount = booking.AttendeeCount,
            BookedById = booking.BookedById,
            BookedByName = booking.BookedByName,
            Department = booking.Department,
            ContactPhone = booking.ContactPhone,
            StatusId = booking.StatusId,
            StatusName = booking.Status?.NameTH,
            ApprovedByName = booking.ApprovedByName,
            ApprovedAt = booking.ApprovedAt,
            RejectionReason = booking.RejectionReason,
            Remarks = booking.Remarks,
            CreatedAt = booking.CreatedAt
        };

        // Load equipment requests
        dto.RequestedEquipments = await _bookingEquipmentService.GetByBookingIdAsync(id);

        return dto;
    }

    public async Task<RoomBookingDto> CreateAsync(CreateRoomBookingDto dto, string userId, string userName)
    {
        // Validate time slot
        if (!await IsTimeSlotAvailableAsync(dto.RoomId, dto.BookingDate, dto.StartTime, dto.EndTime))
            throw new InvalidOperationException("ช่วงเวลานี้ไม่ว่าง กรุณาเลือกช่วงเวลาอื่น");

        // Get pending status
        var pendingStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "PENDING")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var booking = new RoomBooking
        {
            BookingNumber = await GenerateBookingNumberAsync(),
            RoomId = dto.RoomId,
            LayoutId = dto.LayoutId,
            Subject = dto.Subject,
            Description = dto.Description,
            BookingDate = dto.BookingDate.Date,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            AttendeeCount = dto.AttendeeCount,
            BookedById = userId,
            BookedByName = userName,
            Department = dto.Department,
            ContactPhone = dto.ContactPhone,
            StatusId = pendingStatusId,
            AdditionalServices = dto.AdditionalServices,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.RoomBookings.Add(booking);
        await _context.SaveChangesAsync();

        // Add equipment requests
        if (dto.RequestedEquipments.Count > 0)
        {
            await _bookingEquipmentService.UpdateBookingEquipmentsAsync(booking.Id, dto.RequestedEquipments, userId);
        }

        return (await GetByIdAsync(booking.Id))!;
    }

    public async Task<RoomBookingDto> UpdateAsync(UpdateRoomBookingDto dto, string userId)
    {
        var booking = await _context.RoomBookings.FindAsync(dto.Id);
        if (booking == null)
            throw new InvalidOperationException("ไม่พบการจอง");

        // Check if time slot is available (excluding current booking)
        if (!await IsTimeSlotAvailableAsync(dto.RoomId, dto.BookingDate, dto.StartTime, dto.EndTime, dto.Id))
            throw new InvalidOperationException("ช่วงเวลานี้ไม่ว่าง กรุณาเลือกช่วงเวลาอื่น");

        booking.RoomId = dto.RoomId;
        booking.LayoutId = dto.LayoutId;
        booking.Subject = dto.Subject;
        booking.Description = dto.Description;
        booking.BookingDate = dto.BookingDate.Date;
        booking.StartTime = dto.StartTime;
        booking.EndTime = dto.EndTime;
        booking.AttendeeCount = dto.AttendeeCount;
        booking.Department = dto.Department;
        booking.ContactPhone = dto.ContactPhone;
        booking.AdditionalServices = dto.AdditionalServices;
        booking.Remarks = dto.Remarks;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Update equipment requests
        await _bookingEquipmentService.UpdateBookingEquipmentsAsync(booking.Id, dto.RequestedEquipments, userId);

        return (await GetByIdAsync(booking.Id))!;
    }

    public async Task<bool> CancelAsync(int id, string userId)
    {
        var booking = await _context.RoomBookings.FindAsync(id);
        if (booking == null) return false;

        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.StatusId = cancelledStatusId;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ApproveAsync(ApproveBookingDto dto, string approverId, string approverName)
    {
        var booking = await _context.RoomBookings.FindAsync(dto.Id);
        if (booking == null) return false;

        var statusCode = dto.IsApproved ? "APPROVED" : "REJECTED";
        var newStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == statusCode)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.StatusId = newStatusId;
        booking.ApprovedById = approverId;
        booking.ApprovedByName = approverName;
        booking.ApprovedAt = DateTime.UtcNow;
        booking.RejectionReason = dto.IsApproved ? null : dto.RejectionReason;
        booking.UpdatedBy = approverId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Approve equipment requests
        if (dto.IsApproved && dto.ApprovedEquipments != null)
        {
            await _bookingEquipmentService.ApproveEquipmentsAsync(dto.Id, dto.ApprovedEquipments, approverId);
        }

        return true;
    }

    public async Task<bool> IsTimeSlotAvailableAsync(int roomId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeBookingId = null)
    {
        var query = _context.RoomBookings
            .Where(b => b.RoomId == roomId &&
                        b.BookingDate.Date == date.Date &&
                        b.StartTime < endTime &&
                        b.EndTime > startTime);

        if (excludeBookingId.HasValue)
            query = query.Where(b => b.Id != excludeBookingId.Value);

        // Exclude cancelled bookings
        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        query = query.Where(b => b.StatusId != cancelledStatusId);

        return !await query.AnyAsync();
    }

    public async Task<List<CalendarEventDto>> GetCalendarEventsAsync(int? roomId = null, DateTime? start = null, DateTime? end = null)
    {
        var query = _context.RoomBookings
            .Include(b => b.Room)
            .Include(b => b.Status)
            .Include(b => b.Layout)
            .AsQueryable();

        if (roomId.HasValue)
            query = query.Where(b => b.RoomId == roomId.Value);

        if (start.HasValue)
            query = query.Where(b => b.BookingDate >= start.Value.Date);

        if (end.HasValue)
            query = query.Where(b => b.BookingDate <= end.Value.Date);

        // Exclude cancelled
        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        query = query.Where(b => b.StatusId != cancelledStatusId);

        var bookings = await query.ToListAsync();

        return bookings.Select(b => new CalendarEventDto
        {
            Id = b.Id,
            Title = $"{b.Room?.RoomName}: {b.Subject}",
            Start = b.BookingDate.Date.Add(b.StartTime),
            End = b.BookingDate.Date.Add(b.EndTime),
            Color = GetStatusColor(b.Status?.Code),
            RoomName = b.Room?.RoomName,
            BookedByName = b.BookedByName,
            Status = b.Status?.NameTH,
            LayoutName = b.Layout?.LayoutName
        }).ToList();
    }

    public async Task<string> GenerateBookingNumberAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"RB-{year}-";

        var lastBooking = await _context.RoomBookings
            .Where(b => b.BookingNumber.StartsWith(prefix))
            .OrderByDescending(b => b.BookingNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastBooking != null)
        {
            var lastNumber = lastBooking.BookingNumber.Replace(prefix, "");
            if (int.TryParse(lastNumber, out int num))
                nextNumber = num + 1;
        }

        return $"{prefix}{nextNumber:D4}";
    }

    public async Task<List<BookingEquipmentDto>> GetBookingEquipmentsAsync(int bookingId)
    {
        return await _bookingEquipmentService.GetByBookingIdAsync(bookingId);
    }

    public async Task<List<LayoutSelectDto>> GetAvailableLayoutsForRoomAsync(int roomId)
    {
        var room = await _context.Rooms.FindAsync(roomId);
        if (room == null) return new List<LayoutSelectDto>();

        return await _roomLayoutService.GetRoomLayoutsForSelectionAsync(roomId, room.Capacity);
    }

    public async Task<List<EquipmentSelectDto>> GetAvailableEquipmentsForRoomAsync(int roomId)
    {
        return await _equipmentService.GetRoomEquipmentsForSelectionAsync(roomId);
    }

    private static string GetStatusColor(string? statusCode)
    {
        return statusCode switch
        {
            "PENDING" => "#fbbf24",      // Yellow
            "APPROVED" => "#10b981",     // Green
            "REJECTED" => "#ef4444",     // Red
            "CANCELLED" => "#6b7280",    // Gray
            "COMPLETED" => "#3b82f6",    // Blue
            "IN_PROGRESS" => "#8b5cf6",  // Purple
            _ => "#3b82f6"               // Default Blue
        };
    }
}
