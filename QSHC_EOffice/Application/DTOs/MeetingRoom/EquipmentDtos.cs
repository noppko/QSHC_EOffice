using Microsoft.AspNetCore.Mvc.Rendering;

namespace QSHC_EOffice.Application.DTOs.MeetingRoom;

#region Equipment DTOs

public class EquipmentDto
{
    public int Id { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int EquipmentTypeId { get; set; }
    public string? EquipmentTypeName { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string? Unit { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class EquipmentListDto
{
    public int Id { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? EquipmentTypeName { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string? Unit { get; set; }
    public string? StatusName { get; set; }
    public bool IsActive { get; set; }
}

public class CreateEquipmentDto
{
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int EquipmentTypeId { get; set; }
    public int TotalQuantity { get; set; }
    public int AvailableQuantity { get; set; }
    public string? Unit { get; set; }
    public int StatusId { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateEquipmentDto : CreateEquipmentDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
}

#endregion

#region RoomEquipment DTOs

public class RoomEquipmentDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int EquipmentId { get; set; }
    public string? EquipmentCode { get; set; }
    public string? EquipmentName { get; set; }
    public string? EquipmentTypeName { get; set; }
    public int Quantity { get; set; }
    public string? Unit { get; set; }
    public string? Remarks { get; set; }
}

public class CreateRoomEquipmentDto
{
    public int RoomId { get; set; }
    public int EquipmentId { get; set; }
    public int Quantity { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateRoomEquipmentDto : CreateRoomEquipmentDto
{
    public int Id { get; set; }
}

#endregion

#region BookingEquipment DTOs

public class BookingEquipmentDto
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int EquipmentId { get; set; }
    public string? EquipmentCode { get; set; }
    public string? EquipmentName { get; set; }
    public string? EquipmentTypeName { get; set; }
    public int RequestedQuantity { get; set; }
    public int? ApprovedQuantity { get; set; }
    public string? Unit { get; set; }
    public string? Remarks { get; set; }
}

public class CreateBookingEquipmentDto
{
    public int EquipmentId { get; set; }
    public int RequestedQuantity { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateBookingEquipmentDto : CreateBookingEquipmentDto
{
    public int Id { get; set; }
    public int? ApprovedQuantity { get; set; }
}

#endregion

#region Equipment ViewModels

public class EquipmentIndexViewModel
{
    public List<EquipmentListDto> Equipments { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? EquipmentTypeFilter { get; set; }
    public int? StatusFilter { get; set; }
    public SelectList? EquipmentTypes { get; set; }
    public SelectList? Statuses { get; set; }
}

public class EquipmentFormViewModel
{
    public CreateEquipmentDto? CreateDto { get; set; }
    public UpdateEquipmentDto? UpdateDto { get; set; }
    public SelectList? EquipmentTypes { get; set; }
    public SelectList? Statuses { get; set; }
    public bool IsEdit { get; set; }
}

public class EquipmentSelectDto
{
    public int Id { get; set; }
    public string EquipmentCode { get; set; } = string.Empty;
    public string EquipmentName { get; set; } = string.Empty;
    public string? EquipmentTypeName { get; set; }
    public int AvailableQuantity { get; set; }
    public string? Unit { get; set; }
    public bool IsSelected { get; set; }
    public int RequestedQuantity { get; set; }
}

#endregion
