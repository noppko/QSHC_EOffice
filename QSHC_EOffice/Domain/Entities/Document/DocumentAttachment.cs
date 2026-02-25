namespace QSHC_EOffice.Domain.Entities.Document;

/// <summary>
/// ไฟล์แนบเอกสาร
/// </summary>
public class DocumentAttachment : BaseEntity
{
    /// <summary>
    /// เอกสาร
    /// </summary>
    public int DocumentId { get; set; }

    /// <summary>
    /// ชื่อไฟล์ต้นฉบับ
    /// </summary>
    public string OriginalFileName { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อไฟล์ที่เก็บ
    /// </summary>
    public string StoredFileName { get; set; } = string.Empty;

    /// <summary>
    /// path ที่เก็บ
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// ประเภทไฟล์ (MIME type)
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// ขนาดไฟล์ (bytes)
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// คำอธิบายไฟล์
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// เป็นไฟล์หลักหรือไม่
    /// </summary>
    public bool IsPrimary { get; set; }

    /// <summary>
    /// ลำดับการแสดงผล
    /// </summary>
    public int DisplayOrder { get; set; }

    // Navigation Properties
    public virtual Document? Document { get; set; }
}
