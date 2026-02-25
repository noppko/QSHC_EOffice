namespace QSHC_EOffice.Domain.Entities;

/// <summary>
/// Base entity class ที่ทุก Entity ต้อง inherit
/// มี Audit fields และ Soft Delete support
/// </summary>
public abstract class BaseEntity
{
    /// <summary>
    /// Primary Key - Auto-increment
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// วันที่สร้าง record - default UtcNow
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// วันที่แก้ไขล่าสุด - nullable
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// ผู้สร้าง record - required, max 100 chars
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// ผู้แก้ไขล่าสุด - nullable, max 100 chars
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// สถานะ Active - ใช้สำหรับ Soft Delete
    /// true = Active, false = Deleted
    /// </summary>
    public bool IsActive { get; set; } = true;
}
