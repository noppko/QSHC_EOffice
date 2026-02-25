using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Areas.Admin.Models.ViewModels;

namespace QSHC_EOffice.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class ReferenceValueController : Controller
{
    private readonly IReferenceValueService _service;
    private readonly IMapper _mapper;
    private readonly ILogger<ReferenceValueController> _logger;

    public ReferenceValueController(
        IReferenceValueService service,
        IMapper mapper,
        ILogger<ReferenceValueController> logger)
    {
        _service = service;
        _mapper = mapper;
        _logger = logger;
    }

    // GET: Admin/ReferenceValue
    public async Task<IActionResult> Index(string? category, string? keyword, CancellationToken cancellationToken)
    {
        var allItems = await _service.GetAllAsync(cancellationToken);
        var categories = await _service.GetAllCategoriesAsync(cancellationToken);

        // Filter by category
        if (!string.IsNullOrEmpty(category))
        {
            allItems = allItems.Where(x => x.Category == category);
        }

        // Filter by keyword
        if (!string.IsNullOrEmpty(keyword))
        {
            allItems = allItems.Where(x =>
                x.NameTH.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                (x.NameEN?.Contains(keyword, StringComparison.OrdinalIgnoreCase) ?? false) ||
                x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        var viewModel = new ReferenceValueListViewModel
        {
            Items = allItems.Select(x => new ReferenceValueItemViewModel
            {
                Id = x.Id,
                Category = x.Category,
                Code = x.Code,
                NameTH = x.NameTH,
                NameEN = x.NameEN,
                DisplayOrder = x.DisplayOrder,
                IsSystem = x.IsSystem,
                IsActive = x.IsActive,
                ParentName = x.ParentName
            }),
            SearchCategory = category,
            SearchKeyword = keyword,
            Categories = categories,
            TotalCount = allItems.Count()
        };

        return View(viewModel);
    }

    // GET: Admin/ReferenceValue/Details/5
    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
        {
            return NotFound();
        }

        var children = await _service.GetChildrenAsync(id, cancellationToken);

        var viewModel = new ReferenceValueDetailsViewModel
        {
            Id = item.Id,
            Category = item.Category,
            Code = item.Code,
            NameTH = item.NameTH,
            NameEN = item.NameEN,
            Description = item.Description,
            DisplayOrder = item.DisplayOrder,
            IsSystem = item.IsSystem,
            ParentCategory = item.ParentCategory,
            ParentId = item.ParentId,
            ParentName = item.ParentName,
            Metadata = item.Metadata,
            IsActive = item.IsActive,
            CreatedAt = item.CreatedAt,
            CreatedBy = item.CreatedBy,
            UpdatedAt = item.UpdatedAt,
            UpdatedBy = item.UpdatedBy,
            Children = children.Select(c => new ReferenceValueItemViewModel
            {
                Id = c.Id,
                Category = c.Category,
                Code = c.Code,
                NameTH = c.NameTH,
                NameEN = c.NameEN,
                DisplayOrder = c.DisplayOrder,
                IsSystem = c.IsSystem,
                IsActive = c.IsActive
            })
        };

        return View(viewModel);
    }

    // GET: Admin/ReferenceValue/Create
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var categories = await _service.GetAllCategoriesAsync(cancellationToken);
        var allItems = await _service.GetAllAsync(cancellationToken);

        var viewModel = new CreateReferenceValueViewModel
        {
            ExistingCategories = categories,
            ParentOptions = allItems.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"[{x.Category}] {x.Code} - {x.NameTH}"
            }).ToList()
        };

        return View(viewModel);
    }

    // POST: Admin/ReferenceValue/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateReferenceValueViewModel viewModel, CancellationToken cancellationToken)
    {
        if (ModelState.IsValid)
        {
            // Check duplicate
            if (await _service.IsDuplicateAsync(viewModel.Category, viewModel.Code, null, cancellationToken))
            {
                ModelState.AddModelError("", "Category และ Code นี้มีอยู่แล้วในระบบ");
            }
            else
            {
                try
                {
                    var dto = new CreateReferenceValueDto
                    {
                        Category = viewModel.Category.ToUpperInvariant(),
                        Code = viewModel.Code.ToUpperInvariant(),
                        NameTH = viewModel.NameTH,
                        NameEN = viewModel.NameEN,
                        Description = viewModel.Description,
                        DisplayOrder = viewModel.DisplayOrder,
                        IsSystem = viewModel.IsSystem,
                        ParentCategory = viewModel.ParentCategory,
                        ParentId = viewModel.ParentId,
                        Metadata = viewModel.Metadata
                    };

                    var username = User.Identity?.Name ?? "System";
                    await _service.CreateAsync(dto, username, cancellationToken);

                    TempData["SuccessMessage"] = "เพิ่มข้อมูลสำเร็จ";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating ReferenceValue");
                    ModelState.AddModelError("", "เกิดข้อผิดพลาดในการบันทึกข้อมูล");
                }
            }
        }

        // Reload dropdown data
        var categories = await _service.GetAllCategoriesAsync(cancellationToken);
        var allItems = await _service.GetAllAsync(cancellationToken);
        viewModel.ExistingCategories = categories;
        viewModel.ParentOptions = allItems.Select(x => new SelectListItem
        {
            Value = x.Id.ToString(),
            Text = $"[{x.Category}] {x.Code} - {x.NameTH}"
        }).ToList();

        return View(viewModel);
    }

    // GET: Admin/ReferenceValue/Edit/5
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
        {
            return NotFound();
        }

        if (item.IsSystem)
        {
            TempData["ErrorMessage"] = "ไม่สามารถแก้ไขข้อมูลระบบได้";
            return RedirectToAction(nameof(Index));
        }

        var categories = await _service.GetAllCategoriesAsync(cancellationToken);
        var allItems = await _service.GetAllAsync(cancellationToken);

        var viewModel = new EditReferenceValueViewModel
        {
            Id = item.Id,
            Category = item.Category,
            Code = item.Code,
            NameTH = item.NameTH,
            NameEN = item.NameEN,
            Description = item.Description,
            DisplayOrder = item.DisplayOrder,
            IsSystem = item.IsSystem,
            ParentCategory = item.ParentCategory,
            ParentId = item.ParentId,
            Metadata = item.Metadata,
            IsActive = item.IsActive,
            ExistingCategories = categories,
            ParentOptions = allItems
                .Where(x => x.Id != id) // Exclude self
                .Select(x => new SelectListItem
                {
                    Value = x.Id.ToString(),
                    Text = $"[{x.Category}] {x.Code} - {x.NameTH}",
                    Selected = x.Id == item.ParentId
                }).ToList()
        };

        return View(viewModel);
    }

    // POST: Admin/ReferenceValue/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditReferenceValueViewModel viewModel, CancellationToken cancellationToken)
    {
        if (id != viewModel.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            // Check duplicate (exclude current)
            if (await _service.IsDuplicateAsync(viewModel.Category, viewModel.Code, id, cancellationToken))
            {
                ModelState.AddModelError("", "Category และ Code นี้มีอยู่แล้วในระบบ");
            }
            else
            {
                try
                {
                    var dto = new UpdateReferenceValueDto
                    {
                        Id = viewModel.Id,
                        Category = viewModel.Category.ToUpperInvariant(),
                        Code = viewModel.Code.ToUpperInvariant(),
                        NameTH = viewModel.NameTH,
                        NameEN = viewModel.NameEN,
                        Description = viewModel.Description,
                        DisplayOrder = viewModel.DisplayOrder,
                        IsSystem = viewModel.IsSystem,
                        ParentCategory = viewModel.ParentCategory,
                        ParentId = viewModel.ParentId,
                        Metadata = viewModel.Metadata,
                        IsActive = viewModel.IsActive
                    };

                    var username = User.Identity?.Name ?? "System";
                    await _service.UpdateAsync(dto, username, cancellationToken);

                    TempData["SuccessMessage"] = "แก้ไขข้อมูลสำเร็จ";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating ReferenceValue {Id}", id);
                    ModelState.AddModelError("", "เกิดข้อผิดพลาดในการบันทึกข้อมูล");
                }
            }
        }

        // Reload dropdown data
        var categories = await _service.GetAllCategoriesAsync(cancellationToken);
        var allItems = await _service.GetAllAsync(cancellationToken);
        viewModel.ExistingCategories = categories;
        viewModel.ParentOptions = allItems
            .Where(x => x.Id != id)
            .Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = $"[{x.Category}] {x.Code} - {x.NameTH}",
                Selected = x.Id == viewModel.ParentId
            }).ToList();

        return View(viewModel);
    }

    // GET: Admin/ReferenceValue/Delete/5
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var item = await _service.GetByIdAsync(id, cancellationToken);
        if (item == null)
        {
            return NotFound();
        }

        if (!await _service.CanDeleteAsync(id, cancellationToken))
        {
            TempData["ErrorMessage"] = "ไม่สามารถลบข้อมูลนี้ได้ (เป็นข้อมูลระบบหรือมีข้อมูลลูก)";
            return RedirectToAction(nameof(Index));
        }

        var viewModel = new ReferenceValueDetailsViewModel
        {
            Id = item.Id,
            Category = item.Category,
            Code = item.Code,
            NameTH = item.NameTH,
            NameEN = item.NameEN,
            Description = item.Description,
            DisplayOrder = item.DisplayOrder,
            IsSystem = item.IsSystem,
            IsActive = item.IsActive
        };

        return View(viewModel);
    }

    // POST: Admin/ReferenceValue/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
    {
        try
        {
            var username = User.Identity?.Name ?? "System";
            await _service.DeleteAsync(id, username, cancellationToken);
            TempData["SuccessMessage"] = "ลบข้อมูลสำเร็จ";
        }
        catch (InvalidOperationException ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting ReferenceValue {Id}", id);
            TempData["ErrorMessage"] = "เกิดข้อผิดพลาดในการลบข้อมูล";
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: Admin/ReferenceValue/Restore/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(int id, CancellationToken cancellationToken)
    {
        try
        {
            var username = User.Identity?.Name ?? "System";
            await _service.RestoreAsync(id, username, cancellationToken);
            TempData["SuccessMessage"] = "กู้คืนข้อมูลสำเร็จ";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error restoring ReferenceValue {Id}", id);
            TempData["ErrorMessage"] = "เกิดข้อผิดพลาดในการกู้คืนข้อมูล";
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: Admin/ReferenceValue/GetByCategory - API for AJAX
    [HttpGet]
    public async Task<IActionResult> GetByCategory(string category, CancellationToken cancellationToken)
    {
        var items = await _service.GetSelectListByCategoryAsync(category, cancellationToken);
        return Json(items);
    }
}
