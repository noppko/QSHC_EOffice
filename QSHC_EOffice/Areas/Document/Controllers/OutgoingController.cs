using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using QSHC_EOffice.Application.DTOs.Document;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Data;
using Microsoft.EntityFrameworkCore;

namespace QSHC_EOffice.Areas.Document.Controllers;

[Area("Document")]
[Authorize]
public class OutgoingController : Controller
{
    private readonly IDocumentService _documentService;
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;

    public OutgoingController(
        IDocumentService documentService,
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        _documentService = documentService;
        _context = context;
        _environment = environment;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "Unknown";
    private string GetUserName() => User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Unknown";

    public async Task<IActionResult> Index(string? searchTerm, int? documentTypeId, int? priorityId, int? statusId, DateTime? dateFrom, DateTime? dateTo)
    {
        var documents = await _documentService.GetAllAsync(false, searchTerm, documentTypeId, priorityId, statusId, dateFrom, dateTo);

        var viewModel = new DocumentIndexViewModel
        {
            Documents = documents,
            SearchTerm = searchTerm,
            DocumentTypeFilter = documentTypeId,
            PriorityFilter = priorityId,
            StatusFilter = statusId,
            DateFrom = dateFrom,
            DateTo = dateTo,
            IsIncoming = false,
            DocumentTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_TYPE),
                "Id", "NameTH"),
            Priorities = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_PRIORITY),
                "Id", "NameTH"),
            Statuses = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_STATUS),
                "Id", "NameTH")
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        var viewModel = new DocumentDetailsViewModel
        {
            Document = document,
            CanEdit = true,
            CanRoute = false,
            CanReceive = false
        };

        return View(viewModel);
    }

    public async Task<IActionResult> Create()
    {
        var viewModel = new DocumentFormViewModel
        {
            CreateDto = new CreateDocumentDto
            {
                IsIncoming = false,
                DocumentDate = DateTime.Today,
                ReceivedOrSentDate = DateTime.Today
            },
            DocumentTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_TYPE),
                "Id", "NameTH"),
            Priorities = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_PRIORITY),
                "Id", "NameTH"),
            Confidentialities = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_CONFIDENTIALITY),
                "Id", "NameTH"),
            IsEdit = false,
            IsIncoming = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(DocumentFormViewModel viewModel)
    {
        if (viewModel.CreateDto == null)
            return BadRequest();

        viewModel.CreateDto.IsIncoming = false;

        if (ModelState.IsValid)
        {
            var document = await _documentService.CreateAsync(viewModel.CreateDto, GetUserId(), GetUserName());
            TempData["Success"] = "ลงทะเบียนหนังสือส่งสำเร็จ เลขส่ง: " + document.DocumentNumber;
            return RedirectToAction(nameof(Details), new { id = document.Id });
        }

        viewModel.DocumentTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_TYPE),
            "Id", "NameTH", viewModel.CreateDto.DocumentTypeId);
        viewModel.Priorities = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_PRIORITY),
            "Id", "NameTH", viewModel.CreateDto.PriorityId);
        viewModel.Confidentialities = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_CONFIDENTIALITY),
            "Id", "NameTH", viewModel.CreateDto.ConfidentialityId);
        viewModel.IsIncoming = false;

        return View(viewModel);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        var viewModel = new DocumentFormViewModel
        {
            UpdateDto = new UpdateDocumentDto
            {
                Id = document.Id,
                ReferenceNumber = document.ReferenceNumber,
                DocumentTypeId = document.DocumentTypeId,
                IsIncoming = document.IsIncoming,
                Subject = document.Subject,
                FromOrganization = document.FromOrganization,
                ToOrganization = document.ToOrganization,
                DocumentDate = document.DocumentDate,
                ReceivedOrSentDate = document.ReceivedOrSentDate,
                PriorityId = document.PriorityId,
                ConfidentialityId = document.ConfidentialityId,
                Summary = document.Summary,
                ResponsibleDepartment = document.ResponsibleDepartment,
                ResponsiblePerson = document.ResponsiblePerson,
                DueDate = document.DueDate,
                Remarks = document.Remarks
            },
            DocumentTypes = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_TYPE),
                "Id", "NameTH", document.DocumentTypeId),
            Priorities = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_PRIORITY),
                "Id", "NameTH", document.PriorityId),
            Confidentialities = new SelectList(
                await GetReferenceValues(ReferenceCategories.DOCUMENT_CONFIDENTIALITY),
                "Id", "NameTH", document.ConfidentialityId),
            IsEdit = true,
            IsIncoming = false
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(DocumentFormViewModel viewModel)
    {
        if (viewModel.UpdateDto == null)
            return BadRequest();

        if (ModelState.IsValid)
        {
            await _documentService.UpdateAsync(viewModel.UpdateDto, GetUserName());
            TempData["Success"] = "แก้ไขหนังสือส่งสำเร็จ";
            return RedirectToAction(nameof(Index));
        }

        viewModel.DocumentTypes = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_TYPE),
            "Id", "NameTH", viewModel.UpdateDto.DocumentTypeId);
        viewModel.Priorities = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_PRIORITY),
            "Id", "NameTH", viewModel.UpdateDto.PriorityId);
        viewModel.Confidentialities = new SelectList(
            await GetReferenceValues(ReferenceCategories.DOCUMENT_CONFIDENTIALITY),
            "Id", "NameTH", viewModel.UpdateDto.ConfidentialityId);
        viewModel.IsEdit = true;
        viewModel.IsIncoming = false;

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id)
    {
        await _documentService.CompleteDocumentAsync(id, GetUserName());
        TempData["Success"] = "ดำเนินการเอกสารเสร็จสิ้น";
        return RedirectToAction(nameof(Details), new { id });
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
