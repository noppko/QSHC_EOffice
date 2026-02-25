using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Data;
using Microsoft.EntityFrameworkCore;

namespace QSHC_EOffice.Areas.MeetingRoom.Controllers;

[Area("MeetingRoom")]
[Authorize]
public class RoomController : Controller
{
    private readonly IRoomService _roomService;
    private readonly IRoomLayoutService _roomLayoutService;
    private readonly IEquipmentService _equipmentService;
    private readonly ApplicationDbContext _context;

    public RoomController(IRoomService roomService, IRoomLayoutService roomLayoutService, IEquipmentService equipmentService, ApplicationDbContext context)
    {
        _roomService = roomService;
        _roomLayoutService = roomLayoutService;
        _equipmentService = equipmentService;
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? roomTypeId, int? statusId)
    {
        var rooms = await _roomService.GetAllAsync(searchTerm, roomTypeId, statusId);

        var viewModel = new RoomIndexViewModel
        {
            Rooms = rooms,
            SearchTerm = searchTerm,
            RoomTypeFilter = roomTypeId,
            StatusFilter = statusId,
            RoomTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_TYPE),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        if (room == null)
            return NotFound();

        return View(room);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new RoomFormViewModel
        {
            CreateDto = new CreateRoomDto(),
            RoomTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_TYPE),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_STATUS),
                "Id", "NameTH"),
            AvailableLayouts = await _roomLayoutService.GetLayoutsForSelectionAsync(),
            AvailableEquipments = await _equipmentService.GetAvailableEquipmentsAsync(),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RoomFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        if (await _roomService.IsRoomCodeExistsAsync(viewModel.CreateDto.RoomCode))
        {
            ModelState.AddModelError("CreateDto.RoomCode", "รหัสห้องนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _roomService.CreateAsync(viewModel.CreateDto, userId);
            TempData["Success"] = "เพิ่มห้องประชุมสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.RoomTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.ROOM_TYPE),
            "Id", "NameTH", viewModel.CreateDto.RoomTypeId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.ROOM_STATUS),
            "Id", "NameTH", viewModel.CreateDto.StatusId);
        viewModel.AvailableLayouts = await _roomLayoutService.GetLayoutsForSelectionAsync();
        viewModel.AvailableEquipments = await _equipmentService.GetAvailableEquipmentsAsync();

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        if (room == null)
            return NotFound();

        var viewModel = new RoomFormViewModel
        {
            UpdateDto = new UpdateRoomDto
            {
                Id = room.Id,
                RoomCode = room.RoomCode,
                RoomName = room.RoomName,
                Description = room.Description,
                Floor = room.Floor,
                Building = room.Building,
                Capacity = room.Capacity,
                RoomTypeId = room.RoomTypeId,
                StatusId = room.StatusId,
                ImagePath = room.ImagePath,
                Remarks = room.Remarks,
                IsActive = room.IsActive,
                SupportedLayoutIds = room.SupportedLayouts.Select(l => l.LayoutId).ToList(),
                Equipments = room.Equipments.Select(e => new CreateRoomEquipmentDto
                {
                    EquipmentId = e.EquipmentId,
                    Quantity = e.Quantity,
                    Remarks = e.Remarks
                }).ToList()
            },
            RoomTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_TYPE),
                "Id", "NameTH", room.RoomTypeId),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.ROOM_STATUS),
                "Id", "NameTH", room.StatusId),
            AvailableLayouts = await _roomLayoutService.GetLayoutsForSelectionAsync(),
            AvailableEquipments = await _equipmentService.GetRoomEquipmentsForSelectionAsync(id),
            IsEdit = true
        };

        // Mark selected layouts
        var selectedLayoutIds = room.SupportedLayouts.Select(l => l.LayoutId).ToHashSet();
        foreach (var layout in viewModel.AvailableLayouts)
        {
            layout.IsSelected = selectedLayoutIds.Contains(layout.Id);
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RoomFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (await _roomService.IsRoomCodeExistsAsync(viewModel.UpdateDto.RoomCode, viewModel.UpdateDto.Id))
        {
            ModelState.AddModelError("UpdateDto.RoomCode", "รหัสห้องนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _roomService.UpdateAsync(viewModel.UpdateDto, userId);
            TempData["Success"] = "แก้ไขห้องประชุมสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.RoomTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.ROOM_TYPE),
            "Id", "NameTH", viewModel.UpdateDto.RoomTypeId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.ROOM_STATUS),
            "Id", "NameTH", viewModel.UpdateDto.StatusId);
        viewModel.AvailableLayouts = await _roomLayoutService.GetLayoutsForSelectionAsync();
        viewModel.AvailableEquipments = await _equipmentService.GetRoomEquipmentsForSelectionAsync(viewModel.UpdateDto.Id);
        viewModel.IsEdit = true;

        return View(viewModel);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var room = await _roomService.GetByIdAsync(id);
        if (room == null)
            return NotFound();

        return View(room);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _roomService.DeleteAsync(id);
            TempData["Success"] = "ลบห้องประชุมสำเร็จ";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<List<dynamic>> GetReferenceValues(string category)
    {
        return await _context.ReferenceValues
            .Where(r => r.Category == category && r.IsActive)
            .OrderBy(r => r.DisplayOrder)
            .Select(r => new { r.Id, r.NameTH })
            .ToListAsync<dynamic>();
    }
}
