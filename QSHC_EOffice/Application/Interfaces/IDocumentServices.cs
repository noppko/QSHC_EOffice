using QSHC_EOffice.Application.DTOs.Document;

namespace QSHC_EOffice.Application.Interfaces;

public interface IDocumentService
{
    // Document CRUD
    Task<List<DocumentListDto>> GetAllAsync(bool isIncoming, string? searchTerm = null, int? documentTypeId = null, int? priorityId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null);
    Task<DocumentDto?> GetByIdAsync(int id);
    Task<DocumentDto> CreateAsync(CreateDocumentDto dto, string userId, string userName);
    Task<DocumentDto> UpdateAsync(UpdateDocumentDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<string> GenerateDocumentNumberAsync(bool isIncoming);

    // Routing
    Task<DocumentRoutingDto> RouteDocumentAsync(CreateDocumentRoutingDto dto, string userId, string userName);
    Task<bool> ReceiveDocumentAsync(ReceiveDocumentDto dto, string userId, string userName);
    Task<List<DocumentRoutingDto>> GetRoutingHistoryAsync(int documentId);
    Task<List<DocumentListDto>> GetPendingReceiveAsync(string userId);

    // Attachments
    Task<DocumentAttachmentDto> AddAttachmentAsync(CreateDocumentAttachmentDto dto, string userId);
    Task<bool> RemoveAttachmentAsync(int attachmentId, string userId);
    Task<DocumentAttachmentDto?> GetAttachmentAsync(int attachmentId);

    // Status
    Task<bool> UpdateStatusAsync(int documentId, int statusId, string userId);
    Task<bool> CompleteDocumentAsync(int documentId, string userId);

    // Dashboard
    Task<DashboardStatDto> GetDashboardStatsAsync();

    // Search/Tracking
    Task<List<DocumentListDto>> SearchAsync(string searchTerm);
    Task<DocumentDto?> TrackByNumberAsync(string documentNumber);
}
