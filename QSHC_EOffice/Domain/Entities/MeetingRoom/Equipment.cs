namespace QSHC_EOffice.Domain.Entities.MeetingRoom;

/// <summary>
/// อุปกรณ์สำหรับห้องประชุม
/// </summary>
public class Equipment : BaseEntity
{
    /// <summary>
    /// รหัสอุปกรณ์
    /// </summary>
    public string EquipmentCode { get; set; } = string.Empty;

    /// <summary>
    /// ชื่ออุปกรณ์
    /// </summary>
    public string EquipmentName { get; set; } = string.Empty;

    /// <summary>
    /// คำอธิบาย
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// ประเภทอุปกรณ์ - FK to ReferenceValue (EQUIPMENT_TYPE)
    /// </summary>
    public int EquipmentTypeId { get; set; }

    /// <summary>
    /// จำนวนทั้งหมด
    /// </summary>
    public int TotalQuantity { get; set; }

    /// <summary>
    /// จำนวนที่พร้อมใช้งาน
    /// </summary>
    public int AvailableQuantity { get; set; }

    /// <summary>
    /// หน่วยนับ
    /// </summary>
    public string? Unit { get; set; }

    /// <summary>
    /// สถานะ - FK to ReferenceValue
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ReferenceValue? EquipmentType { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<RoomEquipment> RoomEquipments { get; set; } = new List<RoomEquipment>();
    public virtual ICollection<BookingEquipment> BookingEquipments { get; set; } = new List<BookingEquipment>();
}
