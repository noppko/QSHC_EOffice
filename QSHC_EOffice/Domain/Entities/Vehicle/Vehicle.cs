namespace QSHC_EOffice.Domain.Entities.Vehicle;

/// <summary>
/// ยานพาหนะ
/// </summary>
public class Vehicle : BaseEntity
{
    /// <summary>
    /// ทะเบียนรถ
    /// </summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>
    /// ยี่ห้อ
    /// </summary>
    public string Brand { get; set; } = string.Empty;

    /// <summary>
    /// รุ่น
    /// </summary>
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// สี
    /// </summary>
    public string? Color { get; set; }

    /// <summary>
    /// ปีจดทะเบียน
    /// </summary>
    public int? Year { get; set; }

    /// <summary>
    /// ประเภทรถ - FK to ReferenceValue (VEHICLE_TYPE)
    /// </summary>
    public int VehicleTypeId { get; set; }

    /// <summary>
    /// ประเภทเชื้อเพลิง - FK to ReferenceValue (FUEL_TYPE)
    /// </summary>
    public int FuelTypeId { get; set; }

    /// <summary>
    /// สถานะ - FK to ReferenceValue (VEHICLE_STATUS)
    /// </summary>
    public int StatusId { get; set; }

    /// <summary>
    /// ความจุผู้โดยสาร
    /// </summary>
    public int SeatCapacity { get; set; }

    /// <summary>
    /// เลขไมล์ปัจจุบัน
    /// </summary>
    public decimal CurrentMileage { get; set; }

    /// <summary>
    /// วันที่ต่อทะเบียนล่าสุด
    /// </summary>
    public DateTime? LastRegistrationDate { get; set; }

    /// <summary>
    /// วันที่หมดอายุทะเบียน
    /// </summary>
    public DateTime? RegistrationExpiryDate { get; set; }

    /// <summary>
    /// วันที่ประกันหมดอายุ
    /// </summary>
    public DateTime? InsuranceExpiryDate { get; set; }

    /// <summary>
    /// วันที่ตรวจสภาพล่าสุด
    /// </summary>
    public DateTime? LastInspectionDate { get; set; }

    /// <summary>
    /// รูปภาพรถ (path)
    /// </summary>
    public string? ImagePath { get; set; }

    /// <summary>
    /// หมายเหตุ
    /// </summary>
    public string? Remarks { get; set; }

    // Navigation Properties
    public virtual ReferenceValue? VehicleType { get; set; }
    public virtual ReferenceValue? FuelType { get; set; }
    public virtual ReferenceValue? Status { get; set; }
    public virtual ICollection<VehicleBooking> Bookings { get; set; } = new List<VehicleBooking>();
    public virtual ICollection<Maintenance> Maintenances { get; set; } = new List<Maintenance>();
    public virtual ICollection<FuelLog> FuelLogs { get; set; } = new List<FuelLog>();
}
