namespace QSHC_EOffice.Domain.Entities.Vehicle;

/// <summary>
/// การจองรถ
/// </summary>
public class VehicleBooking : BaseEntity
{
    /// <summary>
    /// เลขที่การจอง เช่น VB-2024-0001
    /// </summary>
    public string BookingNumber { get; set; } = string.Empty;

    /// <summary>
    /// รถที่จอง
    /// </summary>
    public int VehicleId { get; set; }

    /// <summary>
    /// พนักงานขับรถ
    /// </summary>
    public int? DriverId { get; set; }

    /// <summary>
    /// วัตถุประสงค์การเดินทาง - FK to ReferenceValue (TRIP_PURPOSE)
    /// </summary>
    public int TripPurposeId { get; set; }

    /// <summary>
    /// รายละเอียดการเดินทาง
    /// </summary>
    public string TripDescription { get; set; } = string.Empty;

    /// <summary>
    /// สถานที่ปลายทาง
    /// </summary>
    public string Destination { get; set; } = string.Empty;

    /// <summary>
    /// วันที่เริ่มใช้รถ
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// เวลาเริ่มต้น
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// วันที่สิ้นสุด
    /// </summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// เวลาสิ้นสุด
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// จำนวนผู้โดยสาร
    /// </summary>
    public int PassengerCount { get; set; }

    /// <summary>
    /// รายชื่อผู้โดยสาร
    /// </summary>
    public string? PassengerList { get; set; }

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
    /// เบอร์โทรติดต่อ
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
    /// เลขไมล์ก่อนออกเดินทาง
    /// </summary>
    public decimal? StartMileage { get; set; }

    /// <summary>
    /// เลขไมล์หลังกลับ
    /// </summary>
    public decimal? EndMileage { get; set; }

    /// <summary>
    /// ระยะทางรวม
    /// </summary>
    public decimal? TotalDistance { get; set; }

    /// <summary>
    /// ค่าใช้จ่ายเชื้อเพลิง
    /// </summary>
    public decimal? FuelCost { get; set; }

    /// <summary>
    /// ค่าใช้จ่ายอื่นๆ
    /// </summary>
    public decimal? OtherCost { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Vehicle? Vehicle { get; set; }
    public virtual Driver? Driver { get; set; }
    public virtual ReferenceValue? TripPurpose { get; set; }
    public virtual ReferenceValue? Status { get; set; }
}
