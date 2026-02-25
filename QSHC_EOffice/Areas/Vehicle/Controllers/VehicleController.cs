using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.Vehicle;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Data;
using Microsoft.EntityFrameworkCore;

namespace QSHC_EOffice.Areas.Vehicle.Controllers;

[Area("Vehicle")]
[Authorize]
public class VehicleController : Controller
{
    private readonly IVehicleService _vehicleService;
    private readonly ApplicationDbContext _context;

    public VehicleController(IVehicleService vehicleService, ApplicationDbContext context)
    {
        _vehicleService = vehicleService;
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? vehicleTypeId, int? statusId)
    {
        var vehicles = await _vehicleService.GetAllAsync(searchTerm, vehicleTypeId, statusId);

        var viewModel = new VehicleIndexViewModel
        {
            Vehicles = vehicles,
            SearchTerm = searchTerm,
            VehicleTypeFilter = vehicleTypeId,
            StatusFilter = statusId,
            VehicleTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_TYPE),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id);
        if (vehicle == null)
            return NotFound();

        return View(vehicle);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new VehicleFormViewModel
        {
            CreateDto = new CreateVehicleDto(),
            VehicleTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_TYPE),
                "Id", "NameTH"),
            FuelTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.FUEL_TYPE),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_STATUS),
                "Id", "NameTH"),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        if (await _vehicleService.IsLicensePlateExistsAsync(viewModel.CreateDto.LicensePlate))
        {
            ModelState.AddModelError("CreateDto.LicensePlate", "ทะเบียนรถนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _vehicleService.CreateAsync(viewModel.CreateDto, userId);
            TempData["Success"] = "เพิ่มยานพาหนะสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.VehicleTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.VEHICLE_TYPE),
            "Id", "NameTH", viewModel.CreateDto.VehicleTypeId);
        viewModel.FuelTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.FUEL_TYPE),
            "Id", "NameTH", viewModel.CreateDto.FuelTypeId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.VEHICLE_STATUS),
            "Id", "NameTH", viewModel.CreateDto.StatusId);

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id);
        if (vehicle == null)
            return NotFound();

        var viewModel = new VehicleFormViewModel
        {
            UpdateDto = new UpdateVehicleDto
            {
                Id = vehicle.Id,
                LicensePlate = vehicle.LicensePlate,
                Brand = vehicle.Brand,
                Model = vehicle.Model,
                Color = vehicle.Color,
                Year = vehicle.Year,
                VehicleTypeId = vehicle.VehicleTypeId,
                FuelTypeId = vehicle.FuelTypeId,
                StatusId = vehicle.StatusId,
                SeatCapacity = vehicle.SeatCapacity,
                CurrentMileage = vehicle.CurrentMileage,
                RegistrationExpiryDate = vehicle.RegistrationExpiryDate,
                InsuranceExpiryDate = vehicle.InsuranceExpiryDate,
                ImagePath = vehicle.ImagePath,
                Remarks = vehicle.Remarks,
                IsActive = vehicle.IsActive
            },
            VehicleTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_TYPE),
                "Id", "NameTH", vehicle.VehicleTypeId),
            FuelTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.FUEL_TYPE),
                "Id", "NameTH", vehicle.FuelTypeId),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.VEHICLE_STATUS),
                "Id", "NameTH", vehicle.StatusId),
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(VehicleFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (await _vehicleService.IsLicensePlateExistsAsync(viewModel.UpdateDto.LicensePlate, viewModel.UpdateDto.Id))
        {
            ModelState.AddModelError("UpdateDto.LicensePlate", "ทะเบียนรถนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _vehicleService.UpdateAsync(viewModel.UpdateDto, userId);
            TempData["Success"] = "แก้ไขยานพาหนะสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.VehicleTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.VEHICLE_TYPE),
            "Id", "NameTH", viewModel.UpdateDto.VehicleTypeId);
        viewModel.FuelTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.FUEL_TYPE),
            "Id", "NameTH", viewModel.UpdateDto.FuelTypeId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.VEHICLE_STATUS),
            "Id", "NameTH", viewModel.UpdateDto.StatusId);
        viewModel.IsEdit = true;

        return View(viewModel);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await _vehicleService.GetByIdAsync(id);
        if (vehicle == null)
            return NotFound();

        return View(vehicle);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _vehicleService.DeleteAsync(id);
            TempData["Success"] = "ลบยานพาหนะสำเร็จ";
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
