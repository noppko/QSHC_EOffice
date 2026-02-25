namespace QSHC_EOffice.Domain.Entities.Vehicle;

/// <summary>
/// พนักงานขับรถ
/// </summary>
public class Driver : BaseEntity
{
    /// <summary>
    /// รหัสพนักงาน
    /// </summary>
    public string EmployeeCode { get; set; } = string.Empty;

    /// <summary>
    /// คำนำหน้า - FK to ReferenceValue (TITLE)
    /// </summary>
    public int? TitleId { get; set; }

    /// <summary>
    /// ชื่อ
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// นามสกุล
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อเล่น
    /// </summary>
    public string? NickName { get; set; }

    /// <summary>
    /// เบอร์โทรศัพท์
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// เลขใบขับขี่
    /// </summary>
    public string? LicenseNumber { get; set; }

    /// <summary>
    /// ประเภทใบขับขี่
    /// </summary>
    public string? LicenseType { get; set; }

    /// <summary>
    /// วันที่หมดอายุใบขับขี่
    /// </summary>
    public DateTime? LicenseExpiryDate { get; set; }

    /// <summary>
    /// สถานะ - FK to ReferenceValue (DRIVER_STATUS)
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// รูปภาพ (path)
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ReferenceValue? Title { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<VehicleBooking> Bookings { get; set; } = new List<VehicleBooking>();

    // Computed Properties
    public string FullName => $"{FirstName} {LastName}";
}
