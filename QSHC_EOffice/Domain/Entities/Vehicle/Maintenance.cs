namespace QSHC_EOffice.Domain.Entities.Vehicle;

/// <summary>
/// บันทึกการซ่อมบำรุง
/// </summary>
public class Maintenance : BaseEntity
{
    /// <summary>
    /// เลขที่บันทึก
    /// </summary>
    public string MaintenanceNumber { get; set; } = string.Empty;

    /// <summary>
    /// รถ
    /// </summary>
    public int VehicleId { get; set; }

    /// <summary>
    /// ประเภทการซ่อมบำรุง - FK to ReferenceValue (MAINTENANCE_TYPE)
    /// </summary>
    public int MaintenanceTypeId { get; set; }

    /// <summary>
    /// รายละเอียดการซ่อม
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// วันที่เริ่มซ่อม
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>
    /// วันที่ซ่อมเสร็จ
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// เลขไมล์ตอนซ่อม
    /// </summary>
    public decimal? MileageAtMaintenance { get; set; }

    /// <summary>
    /// ศูนย์บริการ/อู่
    /// </summary>
    public string? ServiceCenter { get; set; }

    /// <summary>
    /// ค่าใช้จ่าย
    /// </summary>
    public decimal Cost { get; set; }

    /// <summary>
    /// สถานะ - FK to ReferenceValue
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// เอกสารแนบ (JSON paths)
    /// </summary>
    public string? Attachments { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Vehicle? Vehicle { get; set; }
    public virtual ReferenceValue? MaintenanceType { get; set; }
    public virtual ReferenceValue? Status { get; set; }
}
