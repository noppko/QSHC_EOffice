namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// อุปกรณ์ประจำห้อง (Many-to-Many)
/// </summary>
public class RoomEquipment : BaseEntity
{
    /// <summary>
    /// ห้องประชุม
    /// </summary>
    public int RoomId { get; set; }

    /// <summary>
    /// อุปกรณ์
    /// </summary>
    public int EquipmentId { get; set; }

    /// <summary>
    /// จำนวน
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Room? Room { get; set; }
    public virtual Equipment? Equipment { get; set; }
}
