using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using System.Security.Claims;

namespace QSHC_EOffice.Areas.MeetingRoom.Controllers;

[Area("MeetingRoom")]
[Authorize]
public class RoomLayoutController : Controller
{
    private readonly IRoomLayoutService _roomLayoutService;

    public RoomLayoutController(IRoomLayoutService roomLayoutService)
    {
        _roomLayoutService = roomLayoutService;
    }

    private string GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

    public async Task<IActionResult> Index(string? searchTerm)
    {
        var layouts = await _roomLayoutService.GetAllAsync(searchTerm);

        var viewModel = new RoomLayoutIndexViewModel
        {
            Layouts = layouts,
            SearchTerm = searchTerm
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var layout = await _roomLayoutService.GetByIdAsync(id);
        if (layout == null)
        {
            TempData["Error"] = "ไม่พบรูปแบบการจัดห้อง";
            return RedirectToAction(nameof(Index));
        }

        return View(layout);
    }

    public IActionResult Create()
    {
        var viewModel = new RoomLayoutFormViewModel
        {
            CreateDto = new CreateRoomLayoutDto
            {
                CapacityPercentage = 100,
                DisplayOrder = 0
            },
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoomLayoutFormViewModel model)
    {
        if (model.CreateDto == null)
        {
            TempData["Error"] = "ข้อมูลไม่ถูกต้อง";
            return RedirectToAction(nameof(Create));
        }

        // Check duplicate code
        if (await _roomLayoutService.IsLayoutCodeExistsAsync(model.CreateDto.LayoutCode))
        {
            ModelState.AddModelError("CreateDto.LayoutCode", "รหัสรูปแบบนี้ถูกใช้งานแล้ว");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        try
        {
            await _roomLayoutService.CreateAsync(model.CreateDto, GetCurrentUserId());
            TempData["Success"] = "เพิ่มรูปแบบการจัดห้องสำเร็จ";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Create));
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var layout = await _roomLayoutService.GetByIdAsync(id);
        if (layout == null)
        {
            TempData["Error"] = "ไม่พบรูปแบบการจัดห้อง";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new RoomLayoutFormViewModel
        {
            UpdateDto = new UpdateRoomLayoutDto
            {
                Id = layout.Id,
                LayoutCode = layout.LayoutCode,
                LayoutName = layout.LayoutName,
                LayoutNameEN = layout.LayoutNameEN,
                Description = layout.Description,
                IconPath = layout.IconPath,
                ImagePath = layout.ImagePath,
                CapacityPercentage = layout.CapacityPercentage,
                DisplayOrder = layout.DisplayOrder,
                Remarks = layout.Remarks,
                IsActive = layout.IsActive
            },
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RoomLayoutFormViewModel model)
    {
        if (model.UpdateDto == null)
        {
            TempData["Error"] = "ข้อมูลไม่ถูกต้อง";
            return RedirectToAction(nameof(Index));
        }

        // Check duplicate code
        if (await _roomLayoutService.IsLayoutCodeExistsAsync(model.UpdateDto.LayoutCode, model.UpdateDto.Id))
        {
            ModelState.AddModelError("UpdateDto.LayoutCode", "รหัสรูปแบบนี้ถูกใช้งานแล้ว");
        }

        if (!ModelState.IsValid)
        {
            model.IsEdit = true;
            return View(model);
        }

        try
        {
            await _roomLayoutService.UpdateAsync(model.UpdateDto, GetCurrentUserId());
            TempData["Success"] = "แก้ไขรูปแบบการจัดห้องสำเร็จ";
            return RedirectToAction(nameof(Index));
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Edit), new { id = model.UpdateDto.Id });
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var layout = await _roomLayoutService.GetByIdAsync(id);
        if (layout == null)
        {
            TempData["Error"] = "ไม่พบรูปแบบการจัดห้อง";
            return RedirectToAction(nameof(Index));
        }

        return View(layout);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _roomLayoutService.DeleteAsync(id);
            TempData["Success"] = "ลบรูปแบบการจัดห้องสำเร็จ";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    // API endpoint to get layouts for a specific room
    [HttpGet]
    public async Task<IActionResult> GetRoomLayouts(int roomId, int capacity)
    {
        var layouts = await _roomLayoutService.GetRoomLayoutsForSelectionAsync(roomId, capacity);
        return Json(layouts);
    }
}
