using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using System.Security.Claims;

namespace QSHC_EOffice.Areas.MeetingRoom.Controllers;

[Area("MeetingRoom")]
[Authorize]
public class EquipmentController : Controller
{
    private readonly IEquipmentService _equipmentService;
    private readonly IReferenceValueService _referenceValueService;

    public EquipmentController(
        IEquipmentService equipmentService,
        IReferenceValueService referenceValueService)
    {
        _equipmentService = equipmentService;
        _referenceValueService = referenceValueService;
    }

    private string GetCurrentUserId() => User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "system";

    public async Task<IActionResult> Index(string? searchTerm, int? equipmentTypeId, int? statusId)
    {
        var equipments = await _equipmentService.GetAllAsync(searchTerm, equipmentTypeId, statusId);
        var equipmentTypes = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_TYPE);
        var statuses = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_STATUS);

        var viewModel = new EquipmentIndexViewModel
        {
            Equipments = equipments,
            SearchTerm = searchTerm,
            EquipmentTypeFilter = equipmentTypeId,
            StatusFilter = statusId,
            EquipmentTypes = new SelectList(equipmentTypes, "Id", "NameTH", equipmentTypeId),
            Statuses = new SelectList(statuses, "Id", "NameTH", statusId)
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null)
        {
            TempData["Error"] = "ไม่พบอุปกรณ์";
            return RedirectToAction(nameof(Index));
        }

        return View(equipment);
    }

    public async Task<IActionResult> Create()
    {
        var equipmentTypes = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_TYPE);
        var statuses = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_STATUS);

        var viewModel = new EquipmentFormViewModel
        {
            CreateDto = new CreateEquipmentDto(),
            EquipmentTypes = new SelectList(equipmentTypes, "Id", "NameTH"),
            Statuses = new SelectList(statuses, "Id", "NameTH"),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EquipmentFormViewModel model)
    {
        if (model.CreateDto == null)
        {
            TempData["Error"] = "ข้อมูลไม่ถูกต้อง";
            return RedirectToAction(nameof(Create));
        }

        // Check duplicate code
        if (await _equipmentService.IsEquipmentCodeExistsAsync(model.CreateDto.EquipmentCode))
        {
            ModelState.AddModelError("CreateDto.EquipmentCode", "รหัสอุปกรณ์นี้ถูกใช้งานแล้ว");
        }

        if (!ModelState.IsValid)
        {
            var equipmentTypes = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_TYPE);
            var statuses = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_STATUS);
            model.EquipmentTypes = new SelectList(equipmentTypes, "Id", "NameTH", model.CreateDto.EquipmentTypeId);
            model.Statuses = new SelectList(statuses, "Id", "NameTH", model.CreateDto.StatusId);
            return View(model);
        }

        try
        {
            await _equipmentService.CreateAsync(model.CreateDto, GetCurrentUserId());
            TempData["Success"] = "เพิ่มอุปกรณ์สำเร็จ";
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
        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null)
        {
            TempData["Error"] = "ไม่พบอุปกรณ์";
            return RedirectToAction(nameof(Index));
        }

        var equipmentTypes = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_TYPE);
        var statuses = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_STATUS);

        var viewModel = new EquipmentFormViewModel
        {
            UpdateDto = new UpdateEquipmentDto
            {
                Id = equipment.Id,
                EquipmentCode = equipment.EquipmentCode,
                EquipmentName = equipment.EquipmentName,
                Description = equipment.Description,
                EquipmentTypeId = equipment.EquipmentTypeId,
                TotalQuantity = equipment.TotalQuantity,
                AvailableQuantity = equipment.AvailableQuantity,
                Unit = equipment.Unit,
                StatusId = equipment.StatusId,
                Remarks = equipment.Remarks,
                IsActive = equipment.IsActive
            },
            EquipmentTypes = new SelectList(equipmentTypes, "Id", "NameTH", equipment.EquipmentTypeId),
            Statuses = new SelectList(statuses, "Id", "NameTH", equipment.StatusId),
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EquipmentFormViewModel model)
    {
        if (model.UpdateDto == null)
        {
            TempData["Error"] = "ข้อมูลไม่ถูกต้อง";
            return RedirectToAction(nameof(Index));
        }

        // Check duplicate code
        if (await _equipmentService.IsEquipmentCodeExistsAsync(model.UpdateDto.EquipmentCode, model.UpdateDto.Id))
        {
            ModelState.AddModelError("UpdateDto.EquipmentCode", "รหัสอุปกรณ์นี้ถูกใช้งานแล้ว");
        }

        if (!ModelState.IsValid)
        {
            var equipmentTypes = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_TYPE);
            var statuses = await _referenceValueService.GetByCategoryAsync(ReferenceCategories.EQUIPMENT_STATUS);
            model.EquipmentTypes = new SelectList(equipmentTypes, "Id", "NameTH", model.UpdateDto.EquipmentTypeId);
            model.Statuses = new SelectList(statuses, "Id", "NameTH", model.UpdateDto.StatusId);
            model.IsEdit = true;
            return View(model);
        }

        try
        {
            await _equipmentService.UpdateAsync(model.UpdateDto, GetCurrentUserId());
            TempData["Success"] = "แก้ไขอุปกรณ์สำเร็จ";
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
        var equipment = await _equipmentService.GetByIdAsync(id);
        if (equipment == null)
        {
            TempData["Error"] = "ไม่พบอุปกรณ์";
            return RedirectToAction(nameof(Index));
        }

        return View(equipment);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _equipmentService.DeleteAsync(id);
            TempData["Success"] = "ลบอุปกรณ์สำเร็จ";
        }
        catch (Exception ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
