namespace QSHC_EOffice.Domain.Constants;

/// <summary>
/// Constants สำหรับ Category ของ ReferenceValue
/// ใช้แทน Enum เพื่อความยืดหยุ่นในการเพิ่ม/แก้ไข
/// </summary>
public static class ReferenceCategories
{
    // Common
    public const string TITLE = "TITLE";
    public const string GENDER = "GENDER";
    public const string BLOOD_TYPE = "BLOOD_TYPE";
    public const string YES_NO = "YES_NO";
    
    // Approval & Status
    public const string APPROVAL_STATUS = "APPROVAL_STATUS";
    public const string BOOKING_STATUS = "BOOKING_STATUS";

    // MeetingRoom
    public const string ROOM_TYPE = "ROOM_TYPE";
    public const string ROOM_STATUS = "ROOM_STATUS";
    public const string EQUIPMENT_TYPE = "EQUIPMENT_TYPE";
    public const string EQUIPMENT_STATUS = "EQUIPMENT_STATUS";

    // Vehicle
    public const string VEHICLE_TYPE = "VEHICLE_TYPE";
    public const string VEHICLE_STATUS = "VEHICLE_STATUS";
    public const string FUEL_TYPE = "FUEL_TYPE";
    public const string DRIVER_STATUS = "DRIVER_STATUS";
    public const string TRIP_PURPOSE = "TRIP_PURPOSE";
    public const string MAINTENANCE_TYPE = "MAINTENANCE_TYPE";
    public const string MAINTENANCE_STATUS = "MAINTENANCE_STATUS";

    // Document
    public const string DOCUMENT_TYPE = "DOCUMENT_TYPE";
    public const string DOCUMENT_STATUS = "DOCUMENT_STATUS";
    public const string DOCUMENT_PRIORITY = "DOCUMENT_PRIORITY";
    public const string DOCUMENT_CONFIDENTIALITY = "DOCUMENT_CONFIDENTIALITY";
    public const string ROUTING_STATUS = "ROUTING_STATUS";

    // Organization
    public const string DEPARTMENT = "DEPARTMENT";
    public const string POSITION = "POSITION";
}
