using System.ComponentModel.DataAnnotations;

namespace QSHC_EOffice.Areas.Admin.Models.ViewModels;

/// <summary>
/// ViewModel สำหรับแสดงรายการ ReferenceValue
/// </summary>
public class ReferenceValueListViewModel
{
    public IEnumerable<ReferenceValueItemViewModel> Items { get; set; } = new List<ReferenceValueItemViewModel>();
    public string? SearchCategory { get; set; }
    public string? SearchKeyword { get; set; }
    public IEnumerable<string> Categories { get; set; } = new List<string>();
    public int TotalCount { get; set; }
}

/// <summary>
/// ViewModel สำหรับแต่ละ item ใน list
/// </summary>
public class ReferenceValueItemViewModel
{
    public int Id { get; set; }
    public string Category { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string NameTH { get; set; } = string.Empty;
    public string? NameEN { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; }
    public string? ParentName { get; set; }
}

/// <summary>
/// ViewModel สำหรับสร้าง ReferenceValue
/// </summary>
public class CreateReferenceValueViewModel
{
    [Required(ErrorMessage = "กรุณาระบุ Category")]
    [MaxLength(100, ErrorMessage = "Category ต้องไม่เกิน 100 ตัวอักษร")]
    [RegularExpression("^[A-Z_]+$", ErrorMessage = "Category ต้องเป็นตัวพิมพ์ใหญ่และ underscore เท่านั้น")]
    [Display(Name = "หมวดหมู่ (Category)")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณาระบุ Code")]
    [MaxLength(50, ErrorMessage = "Code ต้องไม่เกิน 50 ตัวอักษร")]
    [RegularExpression("^[A-Z0-9_]+$", ErrorMessage = "Code ต้องเป็นตัวพิมพ์ใหญ่ ตัวเลข และ underscore เท่านั้น")]
    [Display(Name = "รหัส (Code)")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณาระบุชื่อภาษาไทย")]
    [MaxLength(200, ErrorMessage = "ชื่อภาษาไทยต้องไม่เกิน 200 ตัวอักษร")]
    [Display(Name = "ชื่อภาษาไทย")]
    public string NameTH { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "ชื่อภาษาอังกฤษต้องไม่เกิน 200 ตัวอักษร")]
    [Display(Name = "ชื่อภาษาอังกฤษ")]
    public string? NameEN { get; set; }

    [MaxLength(500, ErrorMessage = "คำอธิบายต้องไม่เกิน 500 ตัวอักษร")]
    [Display(Name = "คำอธิบาย")]
    public string? Description { get; set; }

    [Display(Name = "ลำดับแสดงผล")]
    public int DisplayOrder { get; set; } = 0;

    [Display(Name = "เป็นข้อมูลระบบ")]
    public bool IsSystem { get; set; } = false;

    [MaxLength(100)]
    [Display(Name = "หมวดหมู่แม่")]
    public string? ParentCategory { get; set; }

    [Display(Name = "Parent")]
    public int? ParentId { get; set; }

    [MaxLength(2000, ErrorMessage = "Metadata ต้องไม่เกิน 2000 ตัวอักษร")]
    [Display(Name = "Metadata (JSON)")]
    public string? Metadata { get; set; }

    // For dropdown lists
    public IEnumerable<string> ExistingCategories { get; set; } = new List<string>();
    public IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> ParentOptions { get; set; } = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
}

/// <summary>
/// ViewModel สำหรับแก้ไข ReferenceValue
/// </summary>
public class EditReferenceValueViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "กรุณาระบุ Category")]
    [MaxLength(100, ErrorMessage = "Category ต้องไม่เกิน 100 ตัวอักษร")]
    [RegularExpression("^[A-Z_]+$", ErrorMessage = "Category ต้องเป็นตัวพิมพ์ใหญ่และ underscore เท่านั้น")]
    [Display(Name = "หมวดหมู่ (Category)")]
    public string Category { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณาระบุ Code")]
    [MaxLength(50, ErrorMessage = "Code ต้องไม่เกิน 50 ตัวอักษร")]
    [RegularExpression("^[A-Z0-9_]+$", ErrorMessage = "Code ต้องเป็นตัวพิมพ์ใหญ่ ตัวเลข และ underscore เท่านั้น")]
    [Display(Name = "รหัส (Code)")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณาระบุชื่อภาษาไทย")]
    [MaxLength(200, ErrorMessage = "ชื่อภาษาไทยต้องไม่เกิน 200 ตัวอักษร")]
    [Display(Name = "ชื่อภาษาไทย")]
    public string NameTH { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "ชื่อภาษาอังกฤษต้องไม่เกิน 200 ตัวอักษร")]
    [Display(Name = "ชื่อภาษาอังกฤษ")]
    public string? NameEN { get; set; }

    [MaxLength(500, ErrorMessage = "คำอธิบายต้องไม่เกิน 500 ตัวอักษร")]
    [Display(Name = "คำอธิบาย")]
    public string? Description { get; set; }

    [Display(Name = "ลำดับแสดงผล")]
    public int DisplayOrder { get; set; }

    [Display(Name = "เป็นข้อมูลระบบ")]
    public bool IsSystem { get; set; }

    [MaxLength(100)]
    [Display(Name = "หมวดหมู่แม่")]
    public string? ParentCategory { get; set; }

    [Display(Name = "Parent")]
    public int? ParentId { get; set; }

    [MaxLength(2000, ErrorMessage = "Metadata ต้องไม่เกิน 2000 ตัวอักษร")]
    [Display(Name = "Metadata (JSON)")]
    public string? Metadata { get; set; }

    [Display(Name = "สถานะ Active")]
    public bool IsActive { get; set; }

    // For dropdown lists
    public IEnumerable<string> ExistingCategories { get; set; } = new List<string>();
    public IEnumerable<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> ParentOptions { get; set; } = new List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem>();
}

/// <summary>
/// ViewModel สำหรับแสดงรายละเอียด ReferenceValue
/// </summary>
public class ReferenceValueDetailsViewModel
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
    public IEnumerable<ReferenceValueItemViewModel> Children { get; set; } = new List<ReferenceValueItemViewModel>();
}
