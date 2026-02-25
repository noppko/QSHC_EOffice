using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QSHC_EOffice.Application.DTOs.Document;
using QSHC_EOffice.Application.Interfaces;

namespace QSHC_EOffice.Areas.Document.Controllers;

[Area("Document")]
[Authorize]
public class TrackingController : Controller
{
    private readonly IDocumentService _documentService;

    public TrackingController(IDocumentService documentService)
    {
        _documentService = documentService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.Identity?.Name ?? "Unknown";
    private string GetUserName() => User.FindFirstValue("FullName") ?? User.Identity?.Name ?? "Unknown";

    public async Task<IActionResult> Index(string? searchTerm)
    {
        var viewModel = new DocumentTrackingViewModel
        {
            SearchTerm = searchTerm,
            Results = new List<DocumentListDto>()
        };

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            viewModel.Results = await _documentService.SearchAsync(searchTerm);
        }

        return View(viewModel);
    }

    public async Task<IActionResult> Details(int id)
    {
        var document = await _documentService.GetByIdAsync(id);
        if (document == null)
            return NotFound();

        return View(document);
    }

    [HttpGet]
    public async Task<IActionResult> Track(string documentNumber)
    {
        if (string.IsNullOrWhiteSpace(documentNumber))
            return RedirectToAction(nameof(Index));

        var document = await _documentService.TrackByNumberAsync(documentNumber);
        if (document == null)
        {
            TempData["Error"] = "ไม่พบเอกสารที่ค้นหา";
            return RedirectToAction(nameof(Index), new { searchTerm = documentNumber });
        }

        var viewModel = new DocumentTrackingViewModel
        {
            SearchTerm = documentNumber,
            SelectedDocument = document
        };

        return View("TrackResult", viewModel);
    }

    public async Task<IActionResult> PendingReceive()
    {
        var userId = GetUserId();
        var documents = await _documentService.GetPendingReceiveAsync(userId);
        return View(documents);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Receive(int routingId, string? remarks)
    {
        var dto = new ReceiveDocumentDto
        {
            RoutingId = routingId,
            Remarks = remarks
        };

        await _documentService.ReceiveDocumentAsync(dto, GetUserId(), GetUserName());
        TempData["Success"] = "รับเอกสารสำเร็จ";
        return RedirectToAction(nameof(PendingReceive));
    }
}
