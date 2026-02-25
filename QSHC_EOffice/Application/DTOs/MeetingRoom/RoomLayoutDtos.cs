using Microsoft.AspNetCore.Mvc.Rendering;

namespace QSHC_EOffice.Application.DTOs.MeetingRoom;

#region RoomLayout DTOs

public class RoomLayoutDto
{
    public int Id { get; set; }
    public string LayoutCode { get; set; } = string.Empty;
    public string LayoutName { get; set; } = string.Empty;
    public string? LayoutNameEN { get; set; }
    public string? Description { get; set; }
    public string? IconPath { get; set; }
    public string? ImagePath { get; set; }
    public int CapacityPercentage { get; set; }
    public int DisplayOrder { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class RoomLayoutListDto
{
    public int Id { get; set; }
    public string LayoutCode { get; set; } = string.Empty;
    public string LayoutName { get; set; } = string.Empty;
    public string? LayoutNameEN { get; set; }
    public string? IconPath { get; set; }
    public int CapacityPercentage { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}

public class CreateRoomLayoutDto
{
    public string LayoutCode { get; set; } = string.Empty;
    public string LayoutName { get; set; } = string.Empty;
    public string? LayoutNameEN { get; set; }
    public string? Description { get; set; }
    public string? IconPath { get; set; }
    public string? ImagePath { get; set; }
    public int CapacityPercentage { get; set; } = 100;
    public int DisplayOrder { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateRoomLayoutDto : CreateRoomLayoutDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
}

#endregion

#region RoomLayoutSupport DTOs

public class RoomLayoutSupportDto
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int LayoutId { get; set; }
    public string? LayoutCode { get; set; }
    public string? LayoutName { get; set; }
    public string? IconPath { get; set; }
    public int? MaxCapacity { get; set; }
    public int DefaultCapacity { get; set; }
    public string? Remarks { get; set; }
}

public class CreateRoomLayoutSupportDto
{
    public int RoomId { get; set; }
    public int LayoutId { get; set; }
    public int? MaxCapacity { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateRoomLayoutSupportDto : CreateRoomLayoutSupportDto
{
    public int Id { get; set; }
}

#endregion

#region RoomLayout ViewModels

public class RoomLayoutIndexViewModel
{
    public List<RoomLayoutListDto> Layouts { get; set; } = new();
    public string? SearchTerm { get; set; }
}

public class RoomLayoutFormViewModel
{
    public CreateRoomLayoutDto? CreateDto { get; set; }
    public UpdateRoomLayoutDto? UpdateDto { get; set; }
    public bool IsEdit { get; set; }
}

public class LayoutSelectDto
{
    public int Id { get; set; }
    public string LayoutCode { get; set; } = string.Empty;
    public string LayoutName { get; set; } = string.Empty;
    public string? IconPath { get; set; }
    public int CapacityPercentage { get; set; }
    public int MaxCapacity { get; set; }
    public bool IsSelected { get; set; }
}

#endregion
