namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// การจองห้องประชุม
/// </summary>
public class RoomBooking : BaseEntity
{
    /// <summary>
    /// เลขที่การจอง เช่น BK-2024-0001
    /// </summary>
    public string BookingNumber { get; set; } = string.Empty;

    /// <summary>
    /// ห้องประชุมที่จอง
    /// </summary>
    public int RoomId { get; set; }

    /// <summary>
    /// รูปแบบการจัดห้องที่ต้องการ
    /// </summary>
    public int? LayoutId { get; set; }

    /// <summary>
    /// หัวข้อการประชุม
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// รายละเอียดการประชุม
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// วันที่จอง
    /// </summary>
    public DateTime BookingDate { get; set; }

    /// <summary>
    /// เวลาเริ่มต้น
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// เวลาสิ้นสุด
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// จำนวนผู้เข้าร่วม
    /// </summary>
    public int AttendeeCount { get; set; }

    /// <summary>
    /// ผู้จอง (User ID)
    /// </summary>
    public string BookedById { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อผู้จอง
    /// </summary>
    public string BookedByName { get; set; } = string.Empty;

    /// <summary>
    /// หน่วยงาน/แผนก
    /// </summary>
    public string? Department { get; set; }

    /// <summary>
    /// เบอร์ติดต่อ
    /// </summary>
    public string? ContactPhone { get; set; }

    /// <summary>
    /// สถานะการจอง - FK to ReferenceValue (BOOKING_STATUS)
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// ผู้อนุมัติ
    /// </summary>
    public string? ApprovedById { get; set; }

    /// <summary>
    /// ชื่อผู้อนุมัติ
    /// </summary>
    public string? ApprovedByName { get; set; }

    /// <summary>
    /// วันที่อนุมัติ
    /// </summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>
    /// เหตุผลการปฏิเสธ
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    /// <summary>
    /// ต้องการบริการเพิ่มเติม (JSON)
    /// </summary>
    public string? AdditionalServices { get; set; }

    // Navigation Properties
    public virtual Room? Room { get; set; }
    public virtual RoomLayout? Layout { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<BookingEquipment> BookingEquipments { get; set; } = new List<BookingEquipment>();
}
