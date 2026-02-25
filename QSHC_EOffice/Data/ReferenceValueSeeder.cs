using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Domain.Entities;

namespace QSHC_EOffice.Data;

/// <summary>
/// Seed initial data for ReferenceValue
/// </summary>
public static class ReferenceValueSeeder
{
    public static List<ReferenceValue> GetSeedData()
    {
        var seedData = new List<ReferenceValue>();
        int id = 1;
        const string SYSTEM_USER = "System";

        // TITLE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.TITLE, "MR", "นาย", "Mr.", 1, true),
            CreateRef(id++, ReferenceCategories.TITLE, "MRS", "นาง", "Mrs.", 2, true),
            CreateRef(id++, ReferenceCategories.TITLE, "MISS", "นางสาว", "Miss", 3, true),
            CreateRef(id++, ReferenceCategories.TITLE, "DR", "ดร.", "Dr.", 4, true),
            CreateRef(id++, ReferenceCategories.TITLE, "PROF", "ศ.", "Prof.", 5, true),
            CreateRef(id++, ReferenceCategories.TITLE, "ASSOC_PROF", "รศ.", "Assoc.Prof.", 6, true),
            CreateRef(id++, ReferenceCategories.TITLE, "ASST_PROF", "ผศ.", "Asst.Prof.", 7, true),
        });

        // GENDER
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.GENDER, "MALE", "ชาย", "Male", 1, true),
            CreateRef(id++, ReferenceCategories.GENDER, "FEMALE", "หญิง", "Female", 2, true),
            CreateRef(id++, ReferenceCategories.GENDER, "OTHER", "อื่นๆ", "Other", 3, true),
        });

        // BLOOD_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.BLOOD_TYPE, "A", "A", "A", 1, true),
            CreateRef(id++, ReferenceCategories.BLOOD_TYPE, "B", "B", "B", 2, true),
            CreateRef(id++, ReferenceCategories.BLOOD_TYPE, "AB", "AB", "AB", 3, true),
            CreateRef(id++, ReferenceCategories.BLOOD_TYPE, "O", "O", "O", 4, true),
        });

        // APPROVAL_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.APPROVAL_STATUS, "PENDING", "รอดำเนินการ", "Pending", 1, true),
            CreateRef(id++, ReferenceCategories.APPROVAL_STATUS, "APPROVED", "อนุมัติ", "Approved", 2, true),
            CreateRef(id++, ReferenceCategories.APPROVAL_STATUS, "REJECTED", "ไม่อนุมัติ", "Rejected", 3, true),
            CreateRef(id++, ReferenceCategories.APPROVAL_STATUS, "CANCELLED", "ยกเลิก", "Cancelled", 4, true),
        });

        // BOOKING_STATUS (for MeetingRoom & Vehicle)
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "DRAFT", "แบบร่าง", "Draft", 1, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "PENDING", "รอการอนุมัติ", "Pending Approval", 2, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "APPROVED", "อนุมัติแล้ว", "Approved", 3, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "REJECTED", "ไม่อนุมัติ", "Rejected", 4, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "CANCELLED", "ยกเลิก", "Cancelled", 5, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "COMPLETED", "เสร็จสิ้น", "Completed", 6, true),
            CreateRef(id++, ReferenceCategories.BOOKING_STATUS, "IN_PROGRESS", "กำลังใช้งาน", "In Progress", 7, true),
        });

        // ROOM_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.ROOM_TYPE, "CONFERENCE", "ห้องประชุมใหญ่", "Conference Room", 1, true),
            CreateRef(id++, ReferenceCategories.ROOM_TYPE, "MEETING", "ห้องประชุมย่อย", "Meeting Room", 2, true),
            CreateRef(id++, ReferenceCategories.ROOM_TYPE, "TRAINING", "ห้องอบรม", "Training Room", 3, true),
            CreateRef(id++, ReferenceCategories.ROOM_TYPE, "SEMINAR", "ห้องสัมมนา", "Seminar Room", 4, true),
        });

        // ROOM_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.ROOM_STATUS, "AVAILABLE", "พร้อมใช้งาน", "Available", 1, true),
            CreateRef(id++, ReferenceCategories.ROOM_STATUS, "OCCUPIED", "กำลังใช้งาน", "Occupied", 2, true),
            CreateRef(id++, ReferenceCategories.ROOM_STATUS, "MAINTENANCE", "ปิดปรับปรุง", "Under Maintenance", 3, true),
            CreateRef(id++, ReferenceCategories.ROOM_STATUS, "RESERVED", "จองแล้ว", "Reserved", 4, true),
        });

        // VEHICLE_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.VEHICLE_TYPE, "SEDAN", "รถเก๋ง", "Sedan", 1, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_TYPE, "VAN", "รถตู้", "Van", 2, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_TYPE, "PICKUP", "รถกระบะ", "Pickup", 3, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_TYPE, "BUS", "รถบัส", "Bus", 4, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_TYPE, "AMBULANCE", "รถพยาบาล", "Ambulance", 5, true),
        });

        // VEHICLE_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.VEHICLE_STATUS, "AVAILABLE", "พร้อมใช้งาน", "Available", 1, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_STATUS, "IN_USE", "กำลังใช้งาน", "In Use", 2, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_STATUS, "MAINTENANCE", "ซ่อมบำรุง", "Under Maintenance", 3, true),
            CreateRef(id++, ReferenceCategories.VEHICLE_STATUS, "OUT_OF_SERVICE", "ปลดระวาง", "Out of Service", 4, true),
        });

        // DRIVER_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.DRIVER_STATUS, "AVAILABLE", "พร้อมปฏิบัติงาน", "Available", 1, true),
            CreateRef(id++, ReferenceCategories.DRIVER_STATUS, "ON_DUTY", "ปฏิบัติงาน", "On Duty", 2, true),
            CreateRef(id++, ReferenceCategories.DRIVER_STATUS, "ON_LEAVE", "ลา", "On Leave", 3, true),
            CreateRef(id++, ReferenceCategories.DRIVER_STATUS, "SICK", "ลาป่วย", "Sick Leave", 4, true),
            CreateRef(id++, ReferenceCategories.DRIVER_STATUS, "INACTIVE", "ไม่พร้อมปฏิบัติงาน", "Inactive", 5, true),
        });

        // FUEL_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "GASOLINE_91", "เบนซิน 91", "Gasoline 91", 1, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "GASOLINE_95", "เบนซิน 95", "Gasoline 95", 2, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "GASOHOL_E20", "แก๊สโซฮอล์ E20", "Gasohol E20", 3, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "GASOHOL_E85", "แก๊สโซฮอล์ E85", "Gasohol E85", 4, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "DIESEL", "ดีเซล", "Diesel", 5, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "DIESEL_B7", "ดีเซล B7", "Diesel B7", 6, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "NGV", "ก๊าซ NGV", "NGV", 7, true),
            CreateRef(id++, ReferenceCategories.FUEL_TYPE, "ELECTRIC", "ไฟฟ้า", "Electric", 8, true),
        });

        // TRIP_PURPOSE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "MEETING", "ประชุม", "Meeting", 1, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "TRAINING", "อบรม/สัมมนา", "Training/Seminar", 2, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "INSPECTION", "ตรวจเยี่ยม", "Inspection", 3, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "DELIVERY", "ส่งเอกสาร/พัสดุ", "Delivery", 4, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "PICKUP", "รับ-ส่งบุคคล", "Pickup/Transfer", 5, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "FIELDWORK", "ปฏิบัติงานนอกสถานที่", "Field Work", 6, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "EMERGENCY", "ฉุกเฉิน", "Emergency", 7, true),
            CreateRef(id++, ReferenceCategories.TRIP_PURPOSE, "OTHER", "อื่นๆ", "Other", 99, true),
        });

        // MAINTENANCE_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.MAINTENANCE_TYPE, "SCHEDULED", "ตามกำหนด", "Scheduled", 1, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_TYPE, "PREVENTIVE", "ป้องกัน", "Preventive", 2, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_TYPE, "CORRECTIVE", "แก้ไข", "Corrective", 3, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_TYPE, "EMERGENCY", "ฉุกเฉิน", "Emergency", 4, true),
        });

        // MAINTENANCE_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.MAINTENANCE_STATUS, "SCHEDULED", "นัดหมายแล้ว", "Scheduled", 1, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_STATUS, "IN_PROGRESS", "กำลังดำเนินการ", "In Progress", 2, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_STATUS, "COMPLETED", "เสร็จสิ้น", "Completed", 3, true),
            CreateRef(id++, ReferenceCategories.MAINTENANCE_STATUS, "CANCELLED", "ยกเลิก", "Cancelled", 4, true),
        });

        // DOCUMENT_TYPE
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "INTERNAL", "หนังสือภายใน", "Internal Document", 1, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "EXTERNAL", "หนังสือภายนอก", "External Document", 2, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "ORDER", "คำสั่ง", "Order", 3, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "ANNOUNCEMENT", "ประกาศ", "Announcement", 4, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "MEMO", "บันทึกข้อความ", "Memo", 5, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_TYPE, "INVITATION", "หนังสือเชิญ", "Invitation", 6, true),
        });

        // DOCUMENT_STATUS
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "DRAFT", "แบบร่าง", "Draft", 1, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "REGISTERED", "ลงทะเบียนแล้ว", "Registered", 2, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "ROUTING", "กำลังส่งต่อ", "Routing", 3, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "RECEIVED", "รับแล้ว", "Received", 4, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "COMPLETED", "ดำเนินการเสร็จ", "Completed", 5, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_STATUS, "ARCHIVED", "จัดเก็บแล้ว", "Archived", 6, true),
        });

        // DOCUMENT_PRIORITY
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.DOCUMENT_PRIORITY, "NORMAL", "ปกติ", "Normal", 1, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_PRIORITY, "URGENT", "ด่วน", "Urgent", 2, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_PRIORITY, "VERY_URGENT", "ด่วนมาก", "Very Urgent", 3, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_PRIORITY, "MOST_URGENT", "ด่วนที่สุด", "Most Urgent", 4, true),
        });

        // DOCUMENT_CONFIDENTIALITY
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.DOCUMENT_CONFIDENTIALITY, "NORMAL", "ปกติ", "Normal", 1, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_CONFIDENTIALITY, "CONFIDENTIAL", "ลับ", "Confidential", 2, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_CONFIDENTIALITY, "SECRET", "ลับมาก", "Secret", 3, true),
            CreateRef(id++, ReferenceCategories.DOCUMENT_CONFIDENTIALITY, "TOP_SECRET", "ลับที่สุด", "Top Secret", 4, true),
        });

        // YES_NO
        seedData.AddRange(new[]
        {
            CreateRef(id++, ReferenceCategories.YES_NO, "YES", "ใช่", "Yes", 1, true),
            CreateRef(id++, ReferenceCategories.YES_NO, "NO", "ไม่ใช่", "No", 2, true),
        });

        return seedData;
    }

    private static ReferenceValue CreateRef(int id, string category, string code, string nameTH, string nameEN, int order, bool isSystem)
    {
        return new ReferenceValue
        {
            Id = id,
            Category = category,
            Code = code,
            NameTH = nameTH,
            NameEN = nameEN,
            DisplayOrder = order,
            IsSystem = isSystem,
            IsActive = true,
            CreatedBy = "System",
            CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        };
    }
}
