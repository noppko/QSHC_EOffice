namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// อุปกรณ์ที่ขอใช้ในการจอง (Many-to-Many)
/// </summary>
public class BookingEquipment : BaseEntity
{
    /// <summary>
    /// การจอง
    /// </summary>
    public int BookingId { get; set; }

    /// <summary>
    /// อุปกรณ์
    /// </summary>
    public int EquipmentId { get; set; }

    /// <summary>
    /// จำนวนที่ขอ
    /// </summary>
    public int RequestedQuantity { get; set; }

    /// <summary>
    /// จำนวนที่อนุมัติ
    /// </summary>
    public int? ApprovedQuantity { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual RoomBooking? Booking { get; set; }
    public virtual Equipment? Equipment { get; set; }
}
