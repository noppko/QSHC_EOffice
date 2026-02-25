namespace QSHC_EOffice.Application.DTOs;

/// <summary>
/// DTO สำหรับแสดงรายการ ReferenceValue
/// </summary>
public class ReferenceValueDto
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NameTH { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsSystem { get; set; }
    public string? ParentCategory { get; set; }
    public int? ParentId { get; set; }
    public string? ParentName { get; set; }
    public string? Metadata { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// DTO สำหรับสร้าง ReferenceValue ใหม่
/// </summary>
public class CreateReferenceValueDto
{
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NameTH { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsSystem { get; set; }
    public string? ParentCategory { get; set; }
    public int? ParentId { get; set; }
    public string? Metadata { get; set; }
}

/// <summary>
/// DTO สำหรับแก้ไข ReferenceValue
/// </summary>
public class UpdateReferenceValueDto
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NameTH { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsSystem { get; set; }
    public string? ParentCategory { get; set; }
    public int? ParentId { get; set; }
    public string? Metadata { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO สำหรับ Dropdown/Select options
/// </summary>
public class ReferenceValueSelectDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string NameTH { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public int DisplayOrder { get; set; }
}
