using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.Document;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Constants;
using DocumentEntity = QSHC_EOffice.Domain.Entities.Document.Document;
using DocumentRoutingEntity = QSHC_EOffice.Domain.Entities.Document.DocumentRouting;
using DocumentAttachmentEntity = QSHC_EOffice.Domain.Entities.Document.DocumentAttachment;

namespace QSHC_EOffice.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly ApplicationDbContext _context;

    public DocumentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DocumentListDto>> GetAllAsync(bool isIncoming, string? searchTerm = null, int? documentTypeId = null, int? priorityId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        var query = _context.Documents
            .Include(d => d.DocumentType)
            .Include(d => d.Priority)
            .Include(d => d.Status)
            .Include(d => d.Attachments)
            .Where(d => d.IsIncoming == isIncoming)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(d => d.DocumentNumber.Contains(searchTerm) ||
                                     d.ReferenceNumber.Contains(searchTerm) ||
                                     d.Subject.Contains(searchTerm) ||
                                     (d.FromOrganization != null && d.FromOrganization.Contains(searchTerm)) ||
                                     (d.ToOrganization != null && d.ToOrganization.Contains(searchTerm)));
        }

        if (documentTypeId.HasValue)
            query = query.Where(d => d.DocumentTypeId == documentTypeId.Value);

        if (priorityId.HasValue)
            query = query.Where(d => d.PriorityId == priorityId.Value);

        if (statusId.HasValue)
            query = query.Where(d => d.StatusId == statusId.Value);

        if (dateFrom.HasValue)
            query = query.Where(d => d.DocumentDate >= dateFrom.Value.Date);

        if (dateTo.HasValue)
            query = query.Where(d => d.DocumentDate <= dateTo.Value.Date);

        var documents = await query.OrderByDescending(d => d.DocumentDate)
                                   .ThenByDescending(d => d.DocumentNumber)
                                   .ToListAsync();

        return documents.Select(d => new DocumentListDto
        {
            Id = d.Id,
            DocumentNumber = d.DocumentNumber,
            ReferenceNumber = d.ReferenceNumber,
            DocumentTypeName = d.DocumentType?.NameTH,
            IsIncoming = d.IsIncoming,
            Subject = d.Subject,
            FromOrganization = d.FromOrganization,
            ToOrganization = d.ToOrganization,
            DocumentDate = d.DocumentDate,
            PriorityName = d.Priority?.NameTH,
            PriorityId = d.PriorityId,
            StatusName = d.Status?.NameTH,
            StatusId = d.StatusId,
            RegisteredByName = d.RegisteredByName,
            AttachmentCount = d.Attachments.Count
        }).ToList();
    }

    public async Task<DocumentDto?> GetByIdAsync(int id)
    {
        var document = await _context.Documents
            .Include(d => d.DocumentType)
            .Include(d => d.Priority)
            .Include(d => d.Confidentiality)
            .Include(d => d.Status)
            .Include(d => d.Attachments)
            .Include(d => d.Routings)
                .ThenInclude(r => r.Status)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (document == null) return null;

        return new DocumentDto
        {
            Id = document.Id,
            DocumentNumber = document.DocumentNumber,
            ReferenceNumber = document.ReferenceNumber,
            DocumentTypeId = document.DocumentTypeId,
            DocumentTypeName = document.DocumentType?.NameTH,
            IsIncoming = document.IsIncoming,
            Subject = document.Subject,
            FromOrganization = document.FromOrganization,
            ToOrganization = document.ToOrganization,
            DocumentDate = document.DocumentDate,
            ReceivedOrSentDate = document.ReceivedOrSentDate,
            PriorityId = document.PriorityId,
            PriorityName = document.Priority?.NameTH,
            ConfidentialityId = document.ConfidentialityId,
            ConfidentialityName = document.Confidentiality?.NameTH,
            StatusId = document.StatusId,
            StatusName = document.Status?.NameTH,
            Summary = document.Summary,
            RegisteredById = document.RegisteredById,
            RegisteredByName = document.RegisteredByName,
            ResponsibleDepartment = document.ResponsibleDepartment,
            ResponsiblePerson = document.ResponsiblePerson,
            DueDate = document.DueDate,
            CompletedDate = document.CompletedDate,
            Remarks = document.Remarks,
            IsActive = document.IsActive,
            CreatedAt = document.CreatedAt,
            Attachments = document.Attachments.Select(a => new DocumentAttachmentDto
            {
                Id = a.Id,
                DocumentId = a.DocumentId,
                OriginalFileName = a.OriginalFileName,
                StoredFileName = a.StoredFileName,
                FilePath = a.FilePath,
                ContentType = a.ContentType,
                FileSize = a.FileSize,
                Description = a.Description,
                IsPrimary = a.IsPrimary,
                DisplayOrder = a.DisplayOrder
            }).ToList(),
            Routings = document.Routings.OrderBy(r => r.SequenceNumber).Select(r => new DocumentRoutingDto
            {
                Id = r.Id,
                DocumentId = r.DocumentId,
                SequenceNumber = r.SequenceNumber,
                FromDepartment = r.FromDepartment,
                FromPerson = r.FromPerson,
                ToDepartment = r.ToDepartment,
                ToPerson = r.ToPerson,
                SentDate = r.SentDate,
                ReceivedDate = r.ReceivedDate,
                ReceivedByName = r.ReceivedByName,
                Instructions = r.Instructions,
                StatusId = r.StatusId,
                StatusName = r.Status?.NameTH,
                Remarks = r.Remarks
            }).ToList()
        };
    }

    public async Task<DocumentDto> CreateAsync(CreateDocumentDto dto, string userId, string userName)
    {
        var registeredStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && r.Code == "REGISTERED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var document = new DocumentEntity
        {
            DocumentNumber = await GenerateDocumentNumberAsync(dto.IsIncoming),
            ReferenceNumber = dto.ReferenceNumber,
            DocumentTypeId = dto.DocumentTypeId,
            IsIncoming = dto.IsIncoming,
            Subject = dto.Subject,
            FromOrganization = dto.FromOrganization,
            ToOrganization = dto.ToOrganization,
            DocumentDate = dto.DocumentDate.Date,
            ReceivedOrSentDate = dto.ReceivedOrSentDate.Date,
            PriorityId = dto.PriorityId,
            ConfidentialityId = dto.ConfidentialityId,
            StatusId = registeredStatusId,
            Summary = dto.Summary,
            RegisteredById = userId,
            RegisteredByName = userName,
            ResponsibleDepartment = dto.ResponsibleDepartment,
            ResponsiblePerson = dto.ResponsiblePerson,
            DueDate = dto.DueDate,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Documents.Add(document);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(document.Id))!;
    }

    public async Task<DocumentDto> UpdateAsync(UpdateDocumentDto dto, string userId)
    {
        var document = await _context.Documents.FindAsync(dto.Id);
        if (document == null)
            throw new InvalidOperationException("ไม่พบเอกสาร");

        document.ReferenceNumber = dto.ReferenceNumber;
        document.DocumentTypeId = dto.DocumentTypeId;
        document.Subject = dto.Subject;
        document.FromOrganization = dto.FromOrganization;
        document.ToOrganization = dto.ToOrganization;
        document.DocumentDate = dto.DocumentDate.Date;
        document.ReceivedOrSentDate = dto.ReceivedOrSentDate.Date;
        document.PriorityId = dto.PriorityId;
        document.ConfidentialityId = dto.ConfidentialityId;
        document.Summary = dto.Summary;
        document.ResponsibleDepartment = dto.ResponsibleDepartment;
        document.ResponsiblePerson = dto.ResponsiblePerson;
        document.DueDate = dto.DueDate;
        document.Remarks = dto.Remarks;
        document.UpdatedBy = userId;
        document.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(document.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        if (document == null) return false;

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<string> GenerateDocumentNumberAsync(bool isIncoming)
    {
        var year = DateTime.Now.Year + 543; // Buddhist year
        var prefix = isIncoming ? $"รับ-{year}-" : $"ส่ง-{year}-";

        var lastDocument = await _context.Documents
            .Where(d => d.DocumentNumber.StartsWith(prefix))
            .OrderByDescending(d => d.DocumentNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastDocument != null)
        {
            var lastNumber = lastDocument.DocumentNumber.Replace(prefix, "");
            if (int.TryParse(lastNumber, out int num))
                nextNumber = num + 1;
        }

        return $"{prefix}{nextNumber:D5}";
    }

    public async Task<DocumentRoutingDto> RouteDocumentAsync(CreateDocumentRoutingDto dto, string userId, string userName)
    {
        var lastSequence = await _context.DocumentRoutings
            .Where(r => r.DocumentId == dto.DocumentId)
            .MaxAsync(r => (int?)r.SequenceNumber) ?? 0;

        var routingStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.ROUTING_STATUS && r.Code == "SENT")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        // If no routing status category exists, use a generic one
        if (routingStatusId == 0)
        {
            routingStatusId = await _context.ReferenceValues
                .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && r.Code == "ROUTING")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();
        }

        var routing = new DocumentRoutingEntity
        {
            DocumentId = dto.DocumentId,
            SequenceNumber = lastSequence + 1,
            FromDepartment = dto.FromDepartment,
            FromPerson = dto.FromPerson,
            ToDepartment = dto.ToDepartment,
            ToPerson = dto.ToPerson,
            SentDate = DateTime.UtcNow,
            Instructions = dto.Instructions,
            StatusId = routingStatusId,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.DocumentRoutings.Add(routing);

        // Update document status to ROUTING
        var document = await _context.Documents.FindAsync(dto.DocumentId);
        if (document != null)
        {
            var docRoutingStatusId = await _context.ReferenceValues
                .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && r.Code == "ROUTING")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            document.StatusId = docRoutingStatusId;
            document.UpdatedBy = userId;
            document.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return new DocumentRoutingDto
        {
            Id = routing.Id,
            DocumentId = routing.DocumentId,
            SequenceNumber = routing.SequenceNumber,
            FromDepartment = routing.FromDepartment,
            FromPerson = routing.FromPerson,
            ToDepartment = routing.ToDepartment,
            ToPerson = routing.ToPerson,
            SentDate = routing.SentDate,
            Instructions = routing.Instructions,
            StatusId = routing.StatusId,
            Remarks = routing.Remarks
        };
    }

    public async Task<bool> ReceiveDocumentAsync(ReceiveDocumentDto dto, string userId, string userName)
    {
        var routing = await _context.DocumentRoutings.FindAsync(dto.RoutingId);
        if (routing == null) return false;

        var receivedStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && r.Code == "RECEIVED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        routing.ReceivedDate = DateTime.UtcNow;
        routing.ReceivedById = userId;
        routing.ReceivedByName = userName;
        routing.StatusId = receivedStatusId;
        routing.Remarks = dto.Remarks;
        routing.UpdatedBy = userId;
        routing.UpdatedAt = DateTime.UtcNow;

        // Update document status
        var document = await _context.Documents.FindAsync(routing.DocumentId);
        if (document != null)
        {
            document.StatusId = receivedStatusId;
            document.UpdatedBy = userId;
            document.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<DocumentRoutingDto>> GetRoutingHistoryAsync(int documentId)
    {
        var routings = await _context.DocumentRoutings
            .Include(r => r.Status)
            .Where(r => r.DocumentId == documentId)
            .OrderBy(r => r.SequenceNumber)
            .ToListAsync();

        return routings.Select(r => new DocumentRoutingDto
        {
            Id = r.Id,
            DocumentId = r.DocumentId,
            SequenceNumber = r.SequenceNumber,
            FromDepartment = r.FromDepartment,
            FromPerson = r.FromPerson,
            ToDepartment = r.ToDepartment,
            ToPerson = r.ToPerson,
            SentDate = r.SentDate,
            ReceivedDate = r.ReceivedDate,
            ReceivedByName = r.ReceivedByName,
            Instructions = r.Instructions,
            StatusId = r.StatusId,
            StatusName = r.Status?.NameTH,
            Remarks = r.Remarks
        }).ToList();
    }

    public async Task<List<DocumentListDto>> GetPendingReceiveAsync(string userId)
    {
        // Get document IDs where user's department has pending receive
        var pendingDocIds = await _context.DocumentRoutings
            .Where(r => r.ReceivedDate == null)
            .Select(r => r.DocumentId)
            .Distinct()
            .ToListAsync();

        return await _context.Documents
            .Include(d => d.DocumentType)
            .Include(d => d.Priority)
            .Include(d => d.Status)
            .Where(d => pendingDocIds.Contains(d.Id))
            .OrderByDescending(d => d.DocumentDate)
            .Select(d => new DocumentListDto
            {
                Id = d.Id,
                DocumentNumber = d.DocumentNumber,
                ReferenceNumber = d.ReferenceNumber,
                DocumentTypeName = d.DocumentType != null ? d.DocumentType.NameTH : null,
                IsIncoming = d.IsIncoming,
                Subject = d.Subject,
                FromOrganization = d.FromOrganization,
                ToOrganization = d.ToOrganization,
                DocumentDate = d.DocumentDate,
                PriorityName = d.Priority != null ? d.Priority.NameTH : null,
                PriorityId = d.PriorityId,
                StatusName = d.Status != null ? d.Status.NameTH : null,
                StatusId = d.StatusId,
                RegisteredByName = d.RegisteredByName,
                AttachmentCount = d.Attachments.Count
            })
            .ToListAsync();
    }

    public async Task<DocumentAttachmentDto> AddAttachmentAsync(CreateDocumentAttachmentDto dto, string userId)
    {
        var lastOrder = await _context.DocumentAttachments
            .Where(a => a.DocumentId == dto.DocumentId)
            .MaxAsync(a => (int?)a.DisplayOrder) ?? 0;

        var attachment = new DocumentAttachmentEntity
        {
            DocumentId = dto.DocumentId,
            OriginalFileName = dto.OriginalFileName,
            StoredFileName = dto.StoredFileName,
            FilePath = dto.FilePath,
            ContentType = dto.ContentType,
            FileSize = dto.FileSize,
            Description = dto.Description,
            IsPrimary = dto.IsPrimary,
            DisplayOrder = lastOrder + 1,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.DocumentAttachments.Add(attachment);
        await _context.SaveChangesAsync();

        return new DocumentAttachmentDto
        {
            Id = attachment.Id,
            DocumentId = attachment.DocumentId,
            OriginalFileName = attachment.OriginalFileName,
            StoredFileName = attachment.StoredFileName,
            FilePath = attachment.FilePath,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            Description = attachment.Description,
            IsPrimary = attachment.IsPrimary,
            DisplayOrder = attachment.DisplayOrder
        };
    }

    public async Task<bool> RemoveAttachmentAsync(int attachmentId, string userId)
    {
        var attachment = await _context.DocumentAttachments.FindAsync(attachmentId);
        if (attachment == null) return false;

        _context.DocumentAttachments.Remove(attachment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<DocumentAttachmentDto?> GetAttachmentAsync(int attachmentId)
    {
        var attachment = await _context.DocumentAttachments.FindAsync(attachmentId);
        if (attachment == null) return null;

        return new DocumentAttachmentDto
        {
            Id = attachment.Id,
            DocumentId = attachment.DocumentId,
            OriginalFileName = attachment.OriginalFileName,
            StoredFileName = attachment.StoredFileName,
            FilePath = attachment.FilePath,
            ContentType = attachment.ContentType,
            FileSize = attachment.FileSize,
            Description = attachment.Description,
            IsPrimary = attachment.IsPrimary,
            DisplayOrder = attachment.DisplayOrder
        };
    }

    public async Task<bool> UpdateStatusAsync(int documentId, int statusId, string userId)
    {
        var document = await _context.Documents.FindAsync(documentId);
        if (document == null) return false;

        document.StatusId = statusId;
        document.UpdatedBy = userId;
        document.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CompleteDocumentAsync(int documentId, string userId)
    {
        var document = await _context.Documents.FindAsync(documentId);
        if (document == null) return false;

        var completedStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && r.Code == "COMPLETED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        document.StatusId = completedStatusId;
        document.CompletedDate = DateTime.UtcNow;
        document.UpdatedBy = userId;
        document.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<DashboardStatDto> GetDashboardStatsAsync()
    {
        var today = DateTime.Today;

        var totalIncoming = await _context.Documents.CountAsync(d => d.IsIncoming);
        var totalOutgoing = await _context.Documents.CountAsync(d => !d.IsIncoming);

        var pendingStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.DOCUMENT_STATUS && 
                        (r.Code == "REGISTERED" || r.Code == "ROUTING"))
            .Select(r => r.Id)
            .ToListAsync();

        var pendingDocuments = await _context.Documents
            .CountAsync(d => pendingStatusId.Contains(d.StatusId));

        var overdueDocuments = await _context.Documents
            .CountAsync(d => d.DueDate.HasValue && 
                            d.DueDate < today && 
                            d.CompletedDate == null);

        var todayReceived = await _context.Documents
            .CountAsync(d => d.IsIncoming && 
                            d.ReceivedOrSentDate.Date == today);

        var todaySent = await _context.Documents
            .CountAsync(d => !d.IsIncoming && 
                            d.ReceivedOrSentDate.Date == today);

        return new DashboardStatDto
        {
            TotalIncoming = totalIncoming,
            TotalOutgoing = totalOutgoing,
            PendingDocuments = pendingDocuments,
            OverdueDocuments = overdueDocuments,
            TodayReceived = todayReceived,
            TodaySent = todaySent
        };
    }

    public async Task<List<DocumentListDto>> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<DocumentListDto>();

        return await _context.Documents
            .Include(d => d.DocumentType)
            .Include(d => d.Priority)
            .Include(d => d.Status)
            .Where(d => d.DocumentNumber.Contains(searchTerm) ||
                       d.ReferenceNumber.Contains(searchTerm) ||
                       d.Subject.Contains(searchTerm))
            .OrderByDescending(d => d.DocumentDate)
            .Take(50)
            .Select(d => new DocumentListDto
            {
                Id = d.Id,
                DocumentNumber = d.DocumentNumber,
                ReferenceNumber = d.ReferenceNumber,
                DocumentTypeName = d.DocumentType != null ? d.DocumentType.NameTH : null,
                IsIncoming = d.IsIncoming,
                Subject = d.Subject,
                FromOrganization = d.FromOrganization,
                ToOrganization = d.ToOrganization,
                DocumentDate = d.DocumentDate,
                PriorityName = d.Priority != null ? d.Priority.NameTH : null,
                PriorityId = d.PriorityId,
                StatusName = d.Status != null ? d.Status.NameTH : null,
                StatusId = d.StatusId,
                RegisteredByName = d.RegisteredByName,
                AttachmentCount = d.Attachments.Count
            })
            .ToListAsync();
    }

    public async Task<DocumentDto?> TrackByNumberAsync(string documentNumber)
    {
        var document = await _context.Documents
            .FirstOrDefaultAsync(d => d.DocumentNumber == documentNumber || 
                                      d.ReferenceNumber == documentNumber);

        if (document == null) return null;

        return await GetByIdAsync(document.Id);
    }
}
