namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// รูปแบบการจัดห้องประชุม (Room Layout/Seating Arrangement)
/// </summary>
public class RoomLayout : BaseEntity
{
    /// <summary>
    /// รหัสรูปแบบ เช่น THEATER, CLASSROOM, U_SHAPE
    /// </summary>
    public string LayoutCode { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อรูปแบบ
    /// </summary>
    public string LayoutName { get; set; } = string.Empty;

    /// <summary>
    /// ชื่อรูปแบบ (ภาษาอังกฤษ)
    /// </summary>
    public string? LayoutNameEN { get; set; }

    /// <summary>
    /// คำอธิบาย
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// ไอคอน (svg path หรือ icon class)
    /// </summary>
    public string? IconPath { get; set; }

    /// <summary>
    /// รูปภาพตัวอย่าง
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// จำนวนที่นั่งสูงสุด (เป็น % ของ capacity ห้อง)
    /// เช่น Theater = 100%, Classroom = 60%, U-Shape = 40%
    /// </summary>
    public int CapacityPercentage { get; set; } = 100;

    /// <summary>
    /// ลำดับการแสดงผล
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ICollection<RoomLayoutSupport> SupportedByRooms { get; set; } = new List<RoomLayoutSupport>();
}
