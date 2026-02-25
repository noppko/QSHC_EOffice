namespace QSHC_EOffice.Domain.Entities;

/// <summary>
/// ReferenceValue Entity - ใช้เก็บค่า dropdown, status, category ทั้งหมดแทน Enum
/// เป็น Single Table สำหรับ Reference Data ทั้งหมดในระบบ
/// </summary>
public class ReferenceValue : BaseEntity
{
    /// <summary>
    /// หมวดหมู่ของ Reference เช่น GENDER, BLOOD_TYPE, TITLE
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// รหัสเฉพาะใน Category เช่น MALE, FEMALE, A, B, AB, O
    /// </summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อแสดงผลภาษาไทย
    /// </summary>
    public string NameTH { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อแสดงผลภาษาอังกฤษ
    /// </summary>
    public string? NameEN { get; set; }

    /// <summary>
    /// คำอธิบายเพิ่มเติม
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// ลำดับการแสดงผล - ใช้สำหรับ sorting dropdown
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    /// <summary>
    /// เป็นข้อมูลระบบหรือไม่ - true = ป้องกันลบ/แก้ไข
    /// </summary>
    public bool IsSystem { get; set; } = false;

    /// <summary>
    /// Category ของ Parent สำหรับ hierarchical data
    /// </summary>
    public string? ParentCategory { get; set; }

    /// <summary>
    /// FK to self - Parent ReferenceValue Id
    /// </summary>
    public int? ParentId { get; set; }

    /// <summary>
    /// ข้อมูลเพิ่มเติมในรูปแบบ JSON
    /// </summary>
    public string? Metadata { get; set; }

    // Navigation Properties
    /// <summary>
    /// Parent ReferenceValue
    /// </summary>
    public virtual ReferenceValue? Parent { get; set; }

    /// <summary>
    /// Children ReferenceValues
    /// </summary>
    public virtual ICollection<ReferenceValue> Children { get; set; } = new List<ReferenceValue>();
}
