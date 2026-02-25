namespace QSHC_EOffice.Domain.Entities.Document;

/// <summary>
/// การส่งต่อเอกสาร
/// </summary>
public class DocumentRouting : BaseEntity
{
    /// <summary>
    /// เอกสาร
    /// </summary>
    public int DocumentId { get; set; }

    /// <summary>
    /// ลำดับการส่งต่อ
    /// </summary>
    public int SequenceNumber { get; set; }

    /// <summary>
    /// ส่งจาก (หน่วยงาน)
    /// </summary>
    public string FromDepartment { get; set; } = string.Empty;

    /// <summary>
    /// ส่งจาก (บุคคล)
    /// </summary>
    public string? FromPerson { get; set; }

    /// <summary>
    /// ส่งถึง (หน่วยงาน)
    /// </summary>
    public string ToDepartment { get; set; } = string.Empty;

    /// <summary>
    /// ส่งถึง (บุคคล)
    /// </summary>
    public string? ToPerson { get; set; }

    /// <summary>
    /// วันที่ส่ง
    /// </summary>
    public DateTime SentDate { get; set; }

    /// <summary>
    /// วันที่รับ
    /// </summary>
    public DateTime? ReceivedDate { get; set; }

    /// <summary>
    /// ผู้รับ (User ID)
    /// </summary>
    public string? ReceivedById { get; set; }

    /// <summary>
    /// ชื่อผู้รับ
    /// </summary>
    public string? ReceivedByName { get; set; }

    /// <summary>
    /// คำสั่งการ/ข้อความ
    /// </summary>
    public string? Instructions { get; set; }

    /// <summary>
    /// สถานะ - FK to ReferenceValue
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Document? Document { get; set; }
    public virtual ReferenceValue? Status { get; set; }
}
