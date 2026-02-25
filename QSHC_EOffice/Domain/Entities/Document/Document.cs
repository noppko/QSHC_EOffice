namespace QSHC_EOffice.Domain.Entities.Document;

/// <summary>
/// เอกสาร (หนังสือรับ/ส่ง)
/// </summary>
public class Document : BaseEntity
{
    /// <summary>
    /// เลขที่เอกสาร (เลขรับ/ส่ง)
    /// </summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>
    /// เลขที่หนังสือ
    /// </summary>
    public string ReferenceNumber { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทเอกสาร - FK to ReferenceValue (DOCUMENT_TYPE)
    /// </summary>
    public int DocumentTypeId { get; set; }

    /// <summary>
    /// เป็นหนังสือรับเข้าหรือส่งออก
    /// true = รับเข้า (Incoming), false = ส่งออก (Outgoing)
    /// </summary>
    public bool IsIncoming { get; set; }

    /// <summary>
    /// เรื่อง
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// จาก (หน่วยงาน/บุคคล)
    /// </summary>
    public string? FromOrganization { get; set; }

    /// <summary>
    /// ถึง (หน่วยงาน/บุคคล)
    /// </summary>
    public string? ToOrganization { get; set; }

    /// <summary>
    /// วันที่ลงหนังสือ
    /// </summary>
    public DateTime DocumentDate { get; set; }

    /// <summary>
    /// วันที่รับ/ส่ง
    /// </summary>
    public DateTime ReceivedOrSentDate { get; set; }

    /// <summary>
    /// ความเร่งด่วน - FK to ReferenceValue (DOCUMENT_PRIORITY)
    /// </summary>
    public int PriorityId { get; set; }

    /// <summary>
    /// ชั้นความลับ - FK to ReferenceValue (DOCUMENT_CONFIDENTIALITY)
    /// </summary>
    public int ConfidentialityId { get; set; }

    /// <summary>
    /// สถานะเอกสาร - FK to ReferenceValue (DOCUMENT_STATUS)
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// สาระสำคัญ/เนื้อหาย่อ
    /// </summary>
    public string? Summary { get; set; }

    /// <summary>
    /// ผู้ลงทะเบียน
    /// </summary>
    public string RegisteredById { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อผู้ลงทะเบียน
    /// </summary>
    public string RegisteredByName { get; set; } = string.Empty;

    /// <summary>
    /// หน่วยงานรับผิดชอบ
    /// </summary>
    public string? ResponsibleDepartment { get; set; }

    /// <summary>
    /// ผู้รับผิดชอบ
    /// </summary>
    public string? ResponsiblePerson { get; set; }

    /// <summary>
    /// วันครบกำหนด
    /// </summary>
    public DateTime? DueDate { get; set; }

    /// <summary>
    /// วันที่ดำเนินการเสร็จ
    /// </summary>
    public DateTime? CompletedDate { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ReferenceValue? DocumentType { get; set; }
    public virtual ReferenceValue? Priority { get; set; }
    public virtual ReferenceValue? Confidentiality { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<DocumentAttachment> Attachments { get; set; } = new List<DocumentAttachment>();
    public virtual ICollection<DocumentRouting> Routings { get; set; } = new List<DocumentRouting>();
}
