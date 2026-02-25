namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// ห้องประชุม
/// </summary>
public class Room : BaseEntity
{
    /// <summary>
    /// รหัสห้อง เช่น MR-001
    /// </summary>
    public string RoomCode { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อห้องประชุม
    /// </summary>
    public string RoomName { get; set; } = string.Empty;

    /// <summary>
    /// คำอธิบาย
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// ชั้นที่ตั้ง
    /// </summary>
    public string? Floor { get; set; }

    /// <summary>
    /// อาคาร
    /// </summary>
    public string? Building { get; set; }

    /// <summary>
    /// ความจุ (จำนวนคน)
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// ประเภทห้อง - FK to ReferenceValue (ROOM_TYPE)
    /// </summary>
    public int RoomTypeId { get; set; }

    /// <summary>
    /// สถานะห้อง - FK to ReferenceValue (ROOM_STATUS)
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// รูปภาพห้อง (path)
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// อุปกรณ์พื้นฐาน (JSON array) - Deprecated, use RoomEquipments instead
    /// </summary>
    public string? BasicEquipment { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ReferenceValue? RoomType { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<RoomBooking> Bookings { get; set; } = new List<RoomBooking>();
    public virtual ICollection<RoomEquipment> RoomEquipments { get; set; } = new List<RoomEquipment>();
    public virtual ICollection<RoomLayoutSupport> SupportedLayouts { get; set; } = new List<RoomLayoutSupport>();
}
