using System.ComponentModel.DataAnnotations;

namespace QSHC_EOffice.Models.Auth;

/// <summary>
/// Model สำหรับ Login Request
/// </summary>
public class LoginViewModel
{
    [Required(ErrorMessage = "กรุณากรอกชื่อผู้ใช้")]
    [Display(Name = "ชื่อผู้ใช้")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกรหัสผ่าน")]
    [DataType(DataType.Password)]
    [Display(Name = "รหัสผ่าน")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "จดจำการเข้าสู่ระบบ")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}

/// <summary>
/// Response จาก QSHC Auth API
/// </summary>
public class QSHCAuthResponse
{
    public bool IsSuccess { get; set; }
    public string? Status { get; set; }
    public string? Message { get; set; }
    public QSHCUserData? Data { get; set; }
}

/// <summary>
/// User Data จาก QSHC Auth API
/// </summary>
public class QSHCUserData
{
    public string UserId { get; set; } = string.Empty;
    public string LoginName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Gender { get; set; }
    public string? JobPosition { get; set; }
    public string? Division { get; set; }
    public List<string> Roles { get; set; } = new();
    public string? Email { get; set; }
}

/// <summary>
/// Request body สำหรับส่งไป QSHC Auth API
/// </summary>
public class QSHCAuthRequest
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
