using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Domain.Entities;
using QSHC_EOffice.Domain.Entities.MeetingRoom;
using QSHC_EOffice.Domain.Entities.Vehicle;
using QSHC_EOffice.Domain.Entities.Document;

namespace QSHC_EOffice.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    // Core DbSets
    public DbSet<ReferenceValue> ReferenceValues { get; set; } = null!;

    // MeetingRoom DbSets
    public DbSet<Room> Rooms { get; set; } = null!;
    public DbSet<RoomBooking> RoomBookings { get; set; } = null!;
    public DbSet<Equipment> Equipments { get; set; } = null!;
    public DbSet<RoomEquipment> RoomEquipments { get; set; } = null!;
    public DbSet<BookingEquipment> BookingEquipments { get; set; } = null!;
    public DbSet<RoomLayout> RoomLayouts { get; set; } = null!;
    public DbSet<RoomLayoutSupport> RoomLayoutSupports { get; set; } = null!;

    // Vehicle DbSets
    public DbSet<Domain.Entities.Vehicle.Vehicle> Vehicles { get; set; } = null!;
    public DbSet<Driver> Drivers { get; set; } = null!;
    public DbSet<VehicleBooking> VehicleBookings { get; set; } = null!;
    public DbSet<Maintenance> Maintenances { get; set; } = null!;
    public DbSet<FuelLog> FuelLogs { get; set; } = null!;

    // Document DbSets
    public DbSet<Domain.Entities.Document.Document> Documents { get; set; } = null!;
    public DbSet<DocumentRouting> DocumentRoutings { get; set; } = null!;
    public DbSet<DocumentAttachment> DocumentAttachments { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ===== ReferenceValue Configuration =====
        builder.Entity<ReferenceValue>(entity =>
        {
            entity.ToTable("ReferenceValues");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Category).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Code).IsRequired().HasMaxLength(50);
            entity.Property(e => e.NameTH).IsRequired().HasMaxLength(200);
            entity.Property(e => e.NameEN).HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ParentCategory).HasMaxLength(100);
            entity.Property(e => e.Metadata).HasMaxLength(2000);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.HasIndex(e => new { e.Category, e.Code }).IsUnique().HasDatabaseName("IX_ReferenceValues_Category_Code");
            entity.HasIndex(e => e.Category).HasDatabaseName("IX_ReferenceValues_Category");
            entity.HasOne(e => e.Parent).WithMany(e => e.Children).HasForeignKey(e => e.ParentId).OnDelete(DeleteBehavior.Restrict);
            entity.HasData(ReferenceValueSeeder.GetSeedData());
        });

        // ===== MeetingRoom Configurations =====
        builder.Entity<Room>(entity =>
        {
            entity.ToTable("Rooms");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RoomCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.RoomName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Floor).HasMaxLength(50);
            entity.Property(e => e.Building).HasMaxLength(100);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.BasicEquipment).HasMaxLength(2000);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.RoomCode).IsUnique();
            entity.HasOne(e => e.RoomType).WithMany().HasForeignKey(e => e.RoomTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RoomBooking>(entity =>
        {
            entity.ToTable("RoomBookings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BookingNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(300);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.BookedById).IsRequired().HasMaxLength(100);
            entity.Property(e => e.BookedByName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.ApprovedById).HasMaxLength(100);
            entity.Property(e => e.ApprovedByName).HasMaxLength(200);
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.AdditionalServices).HasMaxLength(2000);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.BookingNumber).IsUnique();
            entity.HasIndex(e => new { e.RoomId, e.BookingDate });
            entity.HasOne(e => e.Room).WithMany(r => r.Bookings).HasForeignKey(e => e.RoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Layout).WithMany().HasForeignKey(e => e.LayoutId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Equipment>(entity =>
        {
            entity.ToTable("Equipments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EquipmentCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.EquipmentName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.EquipmentCode).IsUnique();
            entity.HasOne(e => e.EquipmentType).WithMany().HasForeignKey(e => e.EquipmentTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RoomEquipment>(entity =>
        {
            entity.ToTable("RoomEquipments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => new { e.RoomId, e.EquipmentId }).IsUnique();
            entity.HasOne(e => e.Room).WithMany(r => r.RoomEquipments).HasForeignKey(e => e.RoomId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Equipment).WithMany(eq => eq.RoomEquipments).HasForeignKey(e => e.EquipmentId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<BookingEquipment>(entity =>
        {
            entity.ToTable("BookingEquipments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => new { e.BookingId, e.EquipmentId }).IsUnique();
            entity.HasOne(e => e.Booking).WithMany(b => b.BookingEquipments).HasForeignKey(e => e.BookingId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Equipment).WithMany(eq => eq.BookingEquipments).HasForeignKey(e => e.EquipmentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RoomLayout>(entity =>
        {
            entity.ToTable("RoomLayouts");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LayoutCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.LayoutName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LayoutNameEN).HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IconPath).HasMaxLength(500);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.LayoutCode).IsUnique();
        });

        builder.Entity<RoomLayoutSupport>(entity =>
        {
            entity.ToTable("RoomLayoutSupports");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => new { e.RoomId, e.LayoutId }).IsUnique();
            entity.HasOne(e => e.Room).WithMany(r => r.SupportedLayouts).HasForeignKey(e => e.RoomId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Layout).WithMany(l => l.SupportedByRooms).HasForeignKey(e => e.LayoutId).OnDelete(DeleteBehavior.Cascade);
        });

        // ===== Vehicle Configurations =====
        builder.Entity<Domain.Entities.Vehicle.Vehicle>(entity =>
        {
            entity.ToTable("Vehicles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.LicensePlate).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Brand).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Model).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Color).HasMaxLength(50);
            entity.Property(e => e.CurrentMileage).HasPrecision(12, 2);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.LicensePlate).IsUnique();
            entity.HasOne(e => e.VehicleType).WithMany().HasForeignKey(e => e.VehicleTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FuelType).WithMany().HasForeignKey(e => e.FuelTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Driver>(entity =>
        {
            entity.ToTable("Drivers");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.EmployeeCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.NickName).HasMaxLength(50);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.LicenseNumber).HasMaxLength(50);
            entity.Property(e => e.LicenseType).HasMaxLength(50);
            entity.Property(e => e.ImagePath).HasMaxLength(500);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.EmployeeCode).IsUnique();
            entity.HasOne(e => e.Title).WithMany().HasForeignKey(e => e.TitleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<VehicleBooking>(entity =>
        {
            entity.ToTable("VehicleBookings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.BookingNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TripDescription).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Destination).IsRequired().HasMaxLength(300);
            entity.Property(e => e.PassengerList).HasMaxLength(2000);
            entity.Property(e => e.BookedById).IsRequired().HasMaxLength(100);
            entity.Property(e => e.BookedByName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.ContactPhone).HasMaxLength(20);
            entity.Property(e => e.ApprovedById).HasMaxLength(100);
            entity.Property(e => e.ApprovedByName).HasMaxLength(200);
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.StartMileage).HasPrecision(12, 2);
            entity.Property(e => e.EndMileage).HasPrecision(12, 2);
            entity.Property(e => e.TotalDistance).HasPrecision(12, 2);
            entity.Property(e => e.FuelCost).HasPrecision(12, 2);
            entity.Property(e => e.OtherCost).HasPrecision(12, 2);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.BookingNumber).IsUnique();
            entity.HasIndex(e => new { e.VehicleId, e.StartDate });
            entity.HasOne(e => e.Vehicle).WithMany(v => v.Bookings).HasForeignKey(e => e.VehicleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Driver).WithMany(d => d.Bookings).HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.TripPurpose).WithMany().HasForeignKey(e => e.TripPurposeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<Maintenance>(entity =>
        {
            entity.ToTable("Maintenances");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.MaintenanceNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
            entity.Property(e => e.MileageAtMaintenance).HasPrecision(12, 2);
            entity.Property(e => e.ServiceCenter).HasMaxLength(200);
            entity.Property(e => e.Cost).HasPrecision(12, 2);
            entity.Property(e => e.Attachments).HasMaxLength(2000);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.MaintenanceNumber).IsUnique();
            entity.HasOne(e => e.Vehicle).WithMany(v => v.Maintenances).HasForeignKey(e => e.VehicleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.MaintenanceType).WithMany().HasForeignKey(e => e.MaintenanceTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<FuelLog>(entity =>
        {
            entity.ToTable("FuelLogs");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Liters).HasPrecision(10, 2);
            entity.Property(e => e.PricePerLiter).HasPrecision(10, 2);
            entity.Property(e => e.TotalAmount).HasPrecision(12, 2);
            entity.Property(e => e.MileageAtFuel).HasPrecision(12, 2);
            entity.Property(e => e.Station).HasMaxLength(200);
            entity.Property(e => e.ReceiptNumber).HasMaxLength(50);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => new { e.VehicleId, e.FuelDate });
            entity.HasOne(e => e.Vehicle).WithMany(v => v.FuelLogs).HasForeignKey(e => e.VehicleId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Booking).WithMany().HasForeignKey(e => e.BookingId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.FuelType).WithMany().HasForeignKey(e => e.FuelTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Driver).WithMany().HasForeignKey(e => e.DriverId).OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Document Configurations =====
        builder.Entity<Domain.Entities.Document.Document>(entity =>
        {
            entity.ToTable("Documents");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.DocumentNumber).IsRequired().HasMaxLength(30);
            entity.Property(e => e.ReferenceNumber).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(500);
            entity.Property(e => e.FromOrganization).HasMaxLength(300);
            entity.Property(e => e.ToOrganization).HasMaxLength(300);
            entity.Property(e => e.Summary).HasMaxLength(2000);
            entity.Property(e => e.RegisteredById).IsRequired().HasMaxLength(100);
            entity.Property(e => e.RegisteredByName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ResponsibleDepartment).HasMaxLength(200);
            entity.Property(e => e.ResponsiblePerson).HasMaxLength(200);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.DocumentNumber).IsUnique();
            entity.HasIndex(e => e.ReferenceNumber);
            entity.HasIndex(e => e.DocumentDate);
            entity.HasIndex(e => e.IsIncoming);
            entity.HasOne(e => e.DocumentType).WithMany().HasForeignKey(e => e.DocumentTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Priority).WithMany().HasForeignKey(e => e.PriorityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Confidentiality).WithMany().HasForeignKey(e => e.ConfidentialityId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DocumentRouting>(entity =>
        {
            entity.ToTable("DocumentRoutings");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FromDepartment).IsRequired().HasMaxLength(200);
            entity.Property(e => e.FromPerson).HasMaxLength(200);
            entity.Property(e => e.ToDepartment).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ToPerson).HasMaxLength(200);
            entity.Property(e => e.ReceivedById).HasMaxLength(100);
            entity.Property(e => e.ReceivedByName).HasMaxLength(200);
            entity.Property(e => e.Instructions).HasMaxLength(1000);
            entity.Property(e => e.Remarks).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => new { e.DocumentId, e.SequenceNumber });
            entity.HasOne(e => e.Document).WithMany(d => d.Routings).HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Status).WithMany().HasForeignKey(e => e.StatusId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DocumentAttachment>(entity =>
        {
            entity.ToTable("DocumentAttachments");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.StoredFileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(e => e.ContentType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasIndex(e => e.DocumentId);
            entity.HasOne(e => e.Document).WithMany(d => d.Attachments).HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
