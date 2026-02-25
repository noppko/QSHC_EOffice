namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// ห้องประชุมรองรับรูปแบบการจัดห้องใดบ้าง (Many-to-Many)
/// </summary>
public class RoomLayoutSupport : BaseEntity
{
    /// <summary>
    /// ห้องประชุม
    /// </summary>
    public int RoomId { get; set; }

    /// <summary>
    /// รูปแบบการจัดห้อง
    /// </summary>
    public int LayoutId { get; set; }

    /// <summary>
    /// จำนวนที่นั่งเมื่อใช้รูปแบบนี้ (override ถ้าต่างจาก default)
    /// </summary>
    public int? MaxCapacity { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Room? Room { get; set; }
    public virtual RoomLayout? Layout { get; set; }
}
