using Microsoft.AspNetCore.Mvc.Rendering;

namespace QSHC_EOffice.Application.DTOs.MeetingRoom;

#region Room DTOs

public class RoomDto
{
    public int Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Floor { get; set; }
    public string? Building { get; set; }
    public int Capacity { get; set; }
    public int RoomTypeId { get; set; }
    public string? RoomTypeName { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? ImagePath { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Equipment and Layout
    public List<RoomEquipmentDto> Equipments { get; set; } = new();
    public List<RoomLayoutSupportDto> SupportedLayouts { get; set; } = new();
}

public class RoomListDto
{
    public int Id { get; set; }
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public string? Building { get; set; }
    public int Capacity { get; set; }
    public string? RoomTypeName { get; set; }
    public string? StatusName { get; set; }
    public bool IsActive { get; set; }
    public int EquipmentCount { get; set; }
    public int LayoutCount { get; set; }
}

public class CreateRoomDto
{
    public string RoomCode { get; set; } = string.Empty;
    public string RoomName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Floor { get; set; }
    public string? Building { get; set; }
    public int Capacity { get; set; }
    public int RoomTypeId { get; set; }
    public int StatusId { get; set; }
    public string? ImagePath { get; set; }
    public string? BasicEquipment { get; set; }
    public string? Remarks { get; set; }
    
    // Equipment assignments
    public List<CreateRoomEquipmentDto> Equipments { get; set; } = new();
    // Layout assignments
    public List<int> SupportedLayoutIds { get; set; } = new();
}

public class UpdateRoomDto : CreateRoomDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
}

#endregion

#region RoomBooking DTOs

public class RoomBookingDto
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public int RoomId { get; set; }
    public string? RoomName { get; set; }
    public int? LayoutId { get; set; }
    public string? LayoutName { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int AttendeeCount { get; set; }
    public string BookedById { get; set; } = string.Empty;
    public string BookedByName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ContactPhone { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
    
    // Equipment requests
    public List<BookingEquipmentDto> RequestedEquipments { get; set; } = new();
}

public class RoomBookingListDto
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public string? RoomName { get; set; }
    public string Subject { get; set; } = string.Empty;
    public DateTime BookingDate { get; set; }
    public string TimeRange => $"{StartTime:hh\\:mm} - {EndTime:hh\\:mm}";
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public string BookedByName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? StatusName { get; set; }
    public int StatusId { get; set; }
    public string? LayoutName { get; set; }
    public int EquipmentRequestCount { get; set; }
}

public class CreateRoomBookingDto
{
    public int RoomId { get; set; }
    public int? LayoutId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime BookingDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int AttendeeCount { get; set; }
    public string? Department { get; set; }
    public string? ContactPhone { get; set; }
    public string? AdditionalServices { get; set; }
    public string? Remarks { get; set; }
    
    // Equipment requests
    public List<CreateBookingEquipmentDto> RequestedEquipments { get; set; } = new();
}

public class UpdateRoomBookingDto : CreateRoomBookingDto
{
    public int Id { get; set; }
}

public class ApproveBookingDto
{
    public int Id { get; set; }
    public bool IsApproved { get; set; }
    public string? RejectionReason { get; set; }
    
    // Equipment approval
    public List<UpdateBookingEquipmentDto>? ApprovedEquipments { get; set; }
}

#endregion

#region Calendar DTOs

public class CalendarEventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string? Color { get; set; }
    public string? RoomName { get; set; }
    public string? BookedByName { get; set; }
    public string? Status { get; set; }
    public string? LayoutName { get; set; }
}

#endregion

#region ViewModels for MeetingRoom Area

public class RoomIndexViewModel
{
    public List<RoomListDto> Rooms { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? RoomTypeFilter { get; set; }
    public int? StatusFilter { get; set; }
    public SelectList? RoomTypes { get; set; }
    public SelectList? Statuses { get; set; }
}

public class RoomFormViewModel
{
    public CreateRoomDto? CreateDto { get; set; }
    public UpdateRoomDto? UpdateDto { get; set; }
    public SelectList? RoomTypes { get; set; }
    public SelectList? Statuses { get; set; }
    public List<EquipmentSelectDto> AvailableEquipments { get; set; } = new();
    public List<LayoutSelectDto> AvailableLayouts { get; set; } = new();
    public bool IsEdit { get; set; }
}

public class BookingIndexViewModel
{
    public List<RoomBookingListDto> Bookings { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? RoomFilter { get; set; }
    public int? StatusFilter { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public SelectList? Rooms { get; set; }
    public SelectList? Statuses { get; set; }
}

public class BookingFormViewModel
{
    public CreateRoomBookingDto? CreateDto { get; set; }
    public UpdateRoomBookingDto? UpdateDto { get; set; }
    public SelectList? Rooms { get; set; }
    public List<LayoutSelectDto> AvailableLayouts { get; set; } = new();
    public List<EquipmentSelectDto> AvailableEquipments { get; set; } = new();
    public bool IsEdit { get; set; }
}

public class BookingCalendarViewModel
{
    public List<CalendarEventDto> Events { get; set; } = new();
    public List<RoomListDto> Rooms { get; set; } = new();
    public int? SelectedRoomId { get; set; }
}

#endregion
