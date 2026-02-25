using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QSHC_EOffice.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class RoleController : Controller
{
    private readonly ILogger<RoleController> _logger;

    public RoleController(ILogger<RoleController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // Roles ถูกจัดการผ่าน QSHC Auth API
        // แสดง roles ที่ระบบรองรับ
        var roles = new List<RoleViewModel>
        {
            new() { Name = "Admin", Description = "ผู้ดูแลระบบ - สามารถเข้าถึงทุกฟังก์ชัน" },
            new() { Name = "Manager", Description = "ผู้จัดการ - อนุมัติการจองและเอกสาร" },
            new() { Name = "Approver", Description = "ผู้อนุมัติ - อนุมัติการจองห้องประชุมและยานพาหนะ" },
            new() { Name = "User", Description = "ผู้ใช้งานทั่วไป - จองและดูข้อมูล" }
        };

        return View(new RoleManagementViewModel
        {
            Roles = roles,
            Message = "Roles ถูกกำหนดจากระบบ QSHC Auth ของมหาวิทยาลัย"
        });
    }
}

public class RoleViewModel
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class RoleManagementViewModel
{
    public List<RoleViewModel> Roles { get; set; } = new();
    public string Message { get; set; } = string.Empty;
}
