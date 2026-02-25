using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QSHC_EOffice.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;

    public UserController(ILogger<UserController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        // เนื่องจากใช้ External Auth (QSHC Auth API)
        // การจัดการผู้ใช้จะทำผ่านระบบ AD ของมหาวิทยาลัย
        return View(new UserManagementViewModel
        {
            Message = "การจัดการผู้ใช้งานทำผ่านระบบ Active Directory ของมหาวิทยาลัย",
            HelpText = "กรุณาติดต่อผู้ดูแลระบบ IT เพื่อจัดการบัญชีผู้ใช้"
        });
    }
}

public class UserManagementViewModel
{
    public string Message { get; set; } = string.Empty;
    public string HelpText { get; set; } = string.Empty;
}
