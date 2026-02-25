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
public class DriverController : Controller
{
    private readonly IDriverService _driverService;
    private readonly ApplicationDbContext _context;

    public DriverController(IDriverService driverService, ApplicationDbContext context)
    {
        _driverService = driverService;
        _context = context;
    }

    public async Task<IActionResult> Index(string? searchTerm, int? statusId)
    {
        var drivers = await _driverService.GetAllAsync(searchTerm, statusId);

        var viewModel = new DriverIndexViewModel
        {
            Drivers = drivers,
            SearchTerm = searchTerm,
            StatusFilter = statusId,
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.DRIVER_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var driver = await _driverService.GetByIdAsync(id);
        if (driver == null)
            return NotFound();

        return View(driver);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new DriverFormViewModel
        {
            CreateDto = new CreateDriverDto(),
            Titles = new SelectList(
                await GetReferenceValues(ReferenceCategories.TITLE),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.DRIVER_STATUS),
                "Id", "NameTH"),
            IsEdit = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DriverFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        if (await _driverService.IsEmployeeCodeExistsAsync(viewModel.CreateDto.EmployeeCode))
        {
            ModelState.AddModelError("CreateDto.EmployeeCode", "รหัสพนักงานนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _driverService.CreateAsync(viewModel.CreateDto, userId);
            TempData["Success"] = "เพิ่มพนักงานขับรถสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Titles = new SelectList(
            await GetReferenceValues(ReferenceCategories.TITLE),
            "Id", "NameTH", viewModel.CreateDto.TitleId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.DRIVER_STATUS),
            "Id", "NameTH", viewModel.CreateDto.StatusId);

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var driver = await _driverService.GetByIdAsync(id);
        if (driver == null)
            return NotFound();

        var viewModel = new DriverFormViewModel
        {
            UpdateDto = new UpdateDriverDto
            {
                Id = driver.Id,
                EmployeeCode = driver.EmployeeCode,
                TitleId = driver.TitleId,
                FirstName = driver.FirstName,
                LastName = driver.LastName,
                NickName = driver.NickName,
                PhoneNumber = driver.PhoneNumber,
                LicenseNumber = driver.LicenseNumber,
                LicenseType = driver.LicenseType,
                LicenseExpiryDate = driver.LicenseExpiryDate,
                StatusId = driver.StatusId,
                ImagePath = driver.ImagePath,
                IsActive = driver.IsActive
            },
            Titles = new SelectList(
                await GetReferenceValues(ReferenceCategories.TITLE),
                "Id", "NameTH", driver.TitleId),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.DRIVER_STATUS),
                "Id", "NameTH", driver.StatusId),
            IsEdit = true
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DriverFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (await _driverService.IsEmployeeCodeExistsAsync(viewModel.UpdateDto.EmployeeCode, viewModel.UpdateDto.Id))
        {
            ModelState.AddModelError("UpdateDto.EmployeeCode", "รหัสพนักงานนี้ถูกใช้งานแล้ว");
        }

        if (ModelState.IsValid)
        {
            var userId = User.Identity?.Name ?? "System";
            await _driverService.UpdateAsync(viewModel.UpdateDto, userId);
            TempData["Success"] = "แก้ไขพนักงานขับรถสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.Titles = new SelectList(
            await GetReferenceValues(ReferenceCategories.TITLE),
            "Id", "NameTH", viewModel.UpdateDto.TitleId);
        viewModel.Statuses = new SelectList(
            await GetReferenceValues(ReferenceCategories.DRIVER_STATUS),
            "Id", "NameTH", viewModel.UpdateDto.StatusId);
        viewModel.IsEdit = true;

        return View(viewModel);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var driver = await _driverService.GetByIdAsync(id);
        if (driver == null)
            return NotFound();

        return View(driver);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _driverService.DeleteAsync(id);
            TempData["Success"] = "ลบพนักงานขับรถสำเร็จ";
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
