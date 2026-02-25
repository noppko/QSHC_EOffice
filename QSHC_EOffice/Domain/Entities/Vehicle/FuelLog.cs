namespace QSHC_EOffice.Domain.Entities.Vehicle;

/// <summary>
/// บันทึกการเติมน้ำมัน
/// </summary>
public class FuelLog : BaseEntity
{
    /// <summary>
    /// รถ
    /// </summary>
    public int VehicleId { get; set; }

    /// <summary>
    /// การจอง (ถ้ามี)
    /// </summary>
    public int? BookingId { get; set; }

    /// <summary>
    /// วันที่เติม
    /// </summary>
    public DateTime FuelDate { get; set; }

    /// <summary>
    /// ประเภทเชื้อเพลิง - FK to ReferenceValue (FUEL_TYPE)
    /// </summary>
    public int FuelTypeId { get; set; }

    /// <summary>
    /// จำนวนลิตร
    /// </summary>
    public decimal Liters { get; set; }

    /// <summary>
    /// ราคาต่อลิตร
    /// </summary>
    public decimal PricePerLiter { get; set; }

    /// <summary>
    /// ราคารวม
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// เลขไมล์ตอนเติม
    /// </summary>
    public decimal MileageAtFuel { get; set; }

    /// <summary>
    /// สถานีบริการ
    /// </summary>
    public string? Station { get; set; }

    /// <summary>
    /// เลขที่ใบเสร็จ
    /// </summary>
    public string? ReceiptNumber { get; set; }

    /// <summary>
    /// พนักงานขับรถที่เติม
    /// </summary>
    public int? DriverId { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual Vehicle? Vehicle { get; set; }
    public virtual VehicleBooking? Booking { get; set; }
    public virtual ReferenceValue? FuelType { get; set; }
    public virtual Driver? Driver { get; set; }
}
