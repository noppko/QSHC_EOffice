using Microsoft.AspNetCore.Mvc.Rendering;

namespace QSHC_EOffice.Application.DTOs.Document;

#region Document DTOs

public class DocumentDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public int DocumentTypeId { get; set; }
    public string? DocumentTypeName { get; set; }
    public bool IsIncoming { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? FromOrganization { get; set; }
    public string? ToOrganization { get; set; }
    public DateTime DocumentDate { get; set; }
    public DateTime ReceivedOrSentDate { get; set; }
    public int PriorityId { get; set; }
    public string? PriorityName { get; set; }
    public int ConfidentialityId { get; set; }
    public string? ConfidentialityName { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? Summary { get; set; }
    public string RegisteredById { get; set; } = string.Empty;
    public string RegisteredByName { get; set; } = string.Empty;
    public string? ResponsibleDepartment { get; set; }
    public string? ResponsiblePerson { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedDate { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int AttachmentCount { get; set; }
    public List<DocumentAttachmentDto> Attachments { get; set; } = new();
    public List<DocumentRoutingDto> Routings { get; set; } = new();
}

public class DocumentListDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
    public string? DocumentTypeName { get; set; }
    public bool IsIncoming { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? FromOrganization { get; set; }
    public string? ToOrganization { get; set; }
    public DateTime DocumentDate { get; set; }
    public string? PriorityName { get; set; }
    public int PriorityId { get; set; }
    public string? StatusName { get; set; }
    public int StatusId { get; set; }
    public string RegisteredByName { get; set; } = string.Empty;
    public int AttachmentCount { get; set; }
}

public class CreateDocumentDto
{
    public string ReferenceNumber { get; set; } = string.Empty;
    public int DocumentTypeId { get; set; }
    public bool IsIncoming { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? FromOrganization { get; set; }
    public string? ToOrganization { get; set; }
    public DateTime DocumentDate { get; set; }
    public DateTime ReceivedOrSentDate { get; set; }
    public int PriorityId { get; set; }
    public int ConfidentialityId { get; set; }
    public string? Summary { get; set; }
    public string? ResponsibleDepartment { get; set; }
    public string? ResponsiblePerson { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateDocumentDto : CreateDocumentDto
{
    public int Id { get; set; }
}

#endregion

#region DocumentRouting DTOs

public class DocumentRoutingDto
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public int SequenceNumber { get; set; }
    public string FromDepartment { get; set; } = string.Empty;
    public string? FromPerson { get; set; }
    public string ToDepartment { get; set; } = string.Empty;
    public string? ToPerson { get; set; }
    public DateTime SentDate { get; set; }
    public DateTime? ReceivedDate { get; set; }
    public string? ReceivedByName { get; set; }
    public string? Instructions { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? Remarks { get; set; }
}

public class CreateDocumentRoutingDto
{
    public int DocumentId { get; set; }
    public string FromDepartment { get; set; } = string.Empty;
    public string? FromPerson { get; set; }
    public string ToDepartment { get; set; } = string.Empty;
    public string? ToPerson { get; set; }
    public string? Instructions { get; set; }
    public string? Remarks { get; set; }
}

public class ReceiveDocumentDto
{
    public int RoutingId { get; set; }
    public string? Remarks { get; set; }
}

#endregion

#region DocumentAttachment DTOs

public class DocumentAttachmentDto
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? Description { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
}

public class CreateDocumentAttachmentDto
{
    public int DocumentId { get; set; }
    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? Description { get; set; }
    public bool IsPrimary { get; set; }
}

#endregion

#region ViewModels

public class DocumentIndexViewModel
{
    public List<DocumentListDto> Documents { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? DocumentTypeFilter { get; set; }
    public int? PriorityFilter { get; set; }
    public int? StatusFilter { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool IsIncoming { get; set; }
    public SelectList? DocumentTypes { get; set; }
    public SelectList? Priorities { get; set; }
    public SelectList? Statuses { get; set; }
}

public class DocumentFormViewModel
{
    public CreateDocumentDto? CreateDto { get; set; }
    public UpdateDocumentDto? UpdateDto { get; set; }
    public SelectList? DocumentTypes { get; set; }
    public SelectList? Priorities { get; set; }
    public SelectList? Confidentialities { get; set; }
    public bool IsEdit { get; set; }
    public bool IsIncoming { get; set; }
}

public class DocumentDetailsViewModel
{
    public DocumentDto Document { get; set; } = new();
    public bool CanEdit { get; set; }
    public bool CanRoute { get; set; }
    public bool CanReceive { get; set; }
}

public class DocumentRoutingFormViewModel
{
    public CreateDocumentRoutingDto RoutingDto { get; set; } = new();
    public DocumentDto Document { get; set; } = new();
}

public class DocumentTrackingViewModel
{
    public string? SearchTerm { get; set; }
    public List<DocumentListDto> Results { get; set; } = new();
    public DocumentDto? SelectedDocument { get; set; }
}

public class DashboardStatDto
{
    public int TotalIncoming { get; set; }
    public int TotalOutgoing { get; set; }
    public int PendingDocuments { get; set; }
    public int OverdueDocuments { get; set; }
    public int TodayReceived { get; set; }
    public int TodaySent { get; set; }
}

#endregion
