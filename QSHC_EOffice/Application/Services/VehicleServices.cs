using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.Vehicle;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Constants;
using VehicleEntity = QSHC_EOffice.Domain.Entities.Vehicle.Vehicle;
using DriverEntity = QSHC_EOffice.Domain.Entities.Vehicle.Driver;
using VehicleBookingEntity = QSHC_EOffice.Domain.Entities.Vehicle.VehicleBooking;

namespace QSHC_EOffice.Application.Services;

public class VehicleService : IVehicleService
{
    private readonly ApplicationDbContext _context;

    public VehicleService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VehicleListDto>> GetAllAsync(string? searchTerm = null, int? vehicleTypeId = null, int? statusId = null)
    {
        var query = _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Status)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(v => v.LicensePlate.Contains(searchTerm) ||
                                     v.Brand.Contains(searchTerm) ||
                                     v.Model.Contains(searchTerm));
        }

        if (vehicleTypeId.HasValue)
            query = query.Where(v => v.VehicleTypeId == vehicleTypeId.Value);

        if (statusId.HasValue)
            query = query.Where(v => v.StatusId == statusId.Value);

        var vehicles = await query.OrderBy(v => v.LicensePlate).ToListAsync();

        return vehicles.Select(v => new VehicleListDto
        {
            Id = v.Id,
            LicensePlate = v.LicensePlate,
            Brand = v.Brand,
            Model = v.Model,
            VehicleTypeName = v.VehicleType?.NameTH,
            SeatCapacity = v.SeatCapacity,
            StatusName = v.Status?.NameTH,
            StatusId = v.StatusId,
            IsActive = v.IsActive
        }).ToList();
    }

    public async Task<VehicleDto?> GetByIdAsync(int id)
    {
        var vehicle = await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.FuelType)
            .Include(v => v.Status)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null) return null;

        return new VehicleDto
        {
            Id = vehicle.Id,
            LicensePlate = vehicle.LicensePlate,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Color = vehicle.Color,
            Year = vehicle.Year,
            VehicleTypeId = vehicle.VehicleTypeId,
            VehicleTypeName = vehicle.VehicleType?.NameTH,
            FuelTypeId = vehicle.FuelTypeId,
            FuelTypeName = vehicle.FuelType?.NameTH,
            StatusId = vehicle.StatusId,
            StatusName = vehicle.Status?.NameTH,
            SeatCapacity = vehicle.SeatCapacity,
            CurrentMileage = vehicle.CurrentMileage,
            RegistrationExpiryDate = vehicle.RegistrationExpiryDate,
            InsuranceExpiryDate = vehicle.InsuranceExpiryDate,
            ImagePath = vehicle.ImagePath,
            Remarks = vehicle.Remarks,
            IsActive = vehicle.IsActive,
            CreatedAt = vehicle.CreatedAt
        };
    }

    public async Task<VehicleDto> CreateAsync(CreateVehicleDto dto, string userId)
    {
        var vehicle = new VehicleEntity
        {
            LicensePlate = dto.LicensePlate.ToUpper(),
            Brand = dto.Brand,
            Model = dto.Model,
            Color = dto.Color,
            Year = dto.Year,
            VehicleTypeId = dto.VehicleTypeId,
            FuelTypeId = dto.FuelTypeId,
            StatusId = dto.StatusId,
            SeatCapacity = dto.SeatCapacity,
            CurrentMileage = dto.CurrentMileage,
            RegistrationExpiryDate = dto.RegistrationExpiryDate,
            InsuranceExpiryDate = dto.InsuranceExpiryDate,
            ImagePath = dto.ImagePath,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Vehicles.Add(vehicle);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(vehicle.Id))!;
    }

    public async Task<VehicleDto> UpdateAsync(UpdateVehicleDto dto, string userId)
    {
        var vehicle = await _context.Vehicles.FindAsync(dto.Id);
        if (vehicle == null)
            throw new InvalidOperationException("ไม่พบยานพาหนะ");

        vehicle.LicensePlate = dto.LicensePlate.ToUpper();
        vehicle.Brand = dto.Brand;
        vehicle.Model = dto.Model;
        vehicle.Color = dto.Color;
        vehicle.Year = dto.Year;
        vehicle.VehicleTypeId = dto.VehicleTypeId;
        vehicle.FuelTypeId = dto.FuelTypeId;
        vehicle.StatusId = dto.StatusId;
        vehicle.SeatCapacity = dto.SeatCapacity;
        vehicle.CurrentMileage = dto.CurrentMileage;
        vehicle.RegistrationExpiryDate = dto.RegistrationExpiryDate;
        vehicle.InsuranceExpiryDate = dto.InsuranceExpiryDate;
        vehicle.ImagePath = dto.ImagePath;
        vehicle.Remarks = dto.Remarks;
        vehicle.IsActive = dto.IsActive;
        vehicle.UpdatedBy = userId;
        vehicle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(vehicle.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var vehicle = await _context.Vehicles.FindAsync(id);
        if (vehicle == null) return false;

        var hasBookings = await _context.VehicleBookings.AnyAsync(b => b.VehicleId == id);
        if (hasBookings)
            throw new InvalidOperationException("ไม่สามารถลบยานพาหนะที่มีการจองได้");

        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsLicensePlateExistsAsync(string licensePlate, int? excludeId = null)
    {
        var query = _context.Vehicles.Where(v => v.LicensePlate == licensePlate.ToUpper());
        if (excludeId.HasValue)
            query = query.Where(v => v.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<List<VehicleListDto>> GetAvailableVehiclesAsync(DateTime startDate, DateTime endDate)
    {
        var availableStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.VEHICLE_STATUS && r.Code == "AVAILABLE")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var bookedVehicleIds = await _context.VehicleBookings
            .Where(b => b.StartDate <= endDate && b.EndDate >= startDate)
            .Select(b => b.VehicleId)
            .Distinct()
            .ToListAsync();

        var vehicles = await _context.Vehicles
            .Include(v => v.VehicleType)
            .Include(v => v.Status)
            .Where(v => v.IsActive &&
                        v.StatusId == availableStatusId &&
                        !bookedVehicleIds.Contains(v.Id))
            .OrderBy(v => v.LicensePlate)
            .ToListAsync();

        return vehicles.Select(v => new VehicleListDto
        {
            Id = v.Id,
            LicensePlate = v.LicensePlate,
            Brand = v.Brand,
            Model = v.Model,
            VehicleTypeName = v.VehicleType?.NameTH,
            SeatCapacity = v.SeatCapacity,
            StatusName = v.Status?.NameTH,
            StatusId = v.StatusId,
            IsActive = v.IsActive
        }).ToList();
    }

    public async Task<bool> UpdateMileageAsync(int vehicleId, decimal mileage, string userId)
    {
        var vehicle = await _context.Vehicles.FindAsync(vehicleId);
        if (vehicle == null) return false;

        vehicle.CurrentMileage = mileage;
        vehicle.UpdatedBy = userId;
        vehicle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}

public class DriverService : IDriverService
{
    private readonly ApplicationDbContext _context;

    public DriverService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<DriverListDto>> GetAllAsync(string? searchTerm = null, int? statusId = null)
    {
        var query = _context.Drivers
            .Include(d => d.Title)
            .Include(d => d.Status)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(d => d.EmployeeCode.Contains(searchTerm) ||
                                     d.FirstName.Contains(searchTerm) ||
                                     d.LastName.Contains(searchTerm) ||
                                     (d.NickName != null && d.NickName.Contains(searchTerm)));
        }

        if (statusId.HasValue)
            query = query.Where(d => d.StatusId == statusId.Value);

        var drivers = await query.OrderBy(d => d.EmployeeCode).ToListAsync();

        return drivers.Select(d => new DriverListDto
        {
            Id = d.Id,
            EmployeeCode = d.EmployeeCode,
            FullName = d.FullName,
            NickName = d.NickName,
            PhoneNumber = d.PhoneNumber,
            StatusName = d.Status?.NameTH,
            StatusId = d.StatusId,
            IsActive = d.IsActive
        }).ToList();
    }

    public async Task<DriverDto?> GetByIdAsync(int id)
    {
        var driver = await _context.Drivers
            .Include(d => d.Title)
            .Include(d => d.Status)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (driver == null) return null;

        return new DriverDto
        {
            Id = driver.Id,
            EmployeeCode = driver.EmployeeCode,
            TitleId = driver.TitleId,
            TitleName = driver.Title?.NameTH,
            FirstName = driver.FirstName,
            LastName = driver.LastName,
            NickName = driver.NickName,
            PhoneNumber = driver.PhoneNumber,
            LicenseNumber = driver.LicenseNumber,
            LicenseType = driver.LicenseType,
            LicenseExpiryDate = driver.LicenseExpiryDate,
            StatusId = driver.StatusId,
            StatusName = driver.Status?.NameTH,
            ImagePath = driver.ImagePath,
            IsActive = driver.IsActive
        };
    }

    public async Task<DriverDto> CreateAsync(CreateDriverDto dto, string userId)
    {
        var driver = new DriverEntity
        {
            EmployeeCode = dto.EmployeeCode.ToUpper(),
            TitleId = dto.TitleId,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            NickName = dto.NickName,
            PhoneNumber = dto.PhoneNumber,
            LicenseNumber = dto.LicenseNumber,
            LicenseType = dto.LicenseType,
            LicenseExpiryDate = dto.LicenseExpiryDate,
            StatusId = dto.StatusId,
            ImagePath = dto.ImagePath,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Drivers.Add(driver);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(driver.Id))!;
    }

    public async Task<DriverDto> UpdateAsync(UpdateDriverDto dto, string userId)
    {
        var driver = await _context.Drivers.FindAsync(dto.Id);
        if (driver == null)
            throw new InvalidOperationException("ไม่พบพนักงานขับรถ");

        driver.EmployeeCode = dto.EmployeeCode.ToUpper();
        driver.TitleId = dto.TitleId;
        driver.FirstName = dto.FirstName;
        driver.LastName = dto.LastName;
        driver.NickName = dto.NickName;
        driver.PhoneNumber = dto.PhoneNumber;
        driver.LicenseNumber = dto.LicenseNumber;
        driver.LicenseType = dto.LicenseType;
        driver.LicenseExpiryDate = dto.LicenseExpiryDate;
        driver.StatusId = dto.StatusId;
        driver.ImagePath = dto.ImagePath;
        driver.Remarks = dto.Remarks;
        driver.IsActive = dto.IsActive;
        driver.UpdatedBy = userId;
        driver.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(driver.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var driver = await _context.Drivers.FindAsync(id);
        if (driver == null) return false;

        var hasBookings = await _context.VehicleBookings.AnyAsync(b => b.DriverId == id);
        if (hasBookings)
            throw new InvalidOperationException("ไม่สามารถลบพนักงานขับรถที่มีการจองได้");

        _context.Drivers.Remove(driver);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsEmployeeCodeExistsAsync(string employeeCode, int? excludeId = null)
    {
        var query = _context.Drivers.Where(d => d.EmployeeCode == employeeCode.ToUpper());
        if (excludeId.HasValue)
            query = query.Where(d => d.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<List<DriverListDto>> GetAvailableDriversAsync(DateTime startDate, DateTime endDate)
    {
        var availableStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.DRIVER_STATUS && r.Code == "AVAILABLE")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var busyDriverIds = await _context.VehicleBookings
            .Where(b => b.DriverId.HasValue &&
                        b.StartDate <= endDate &&
                        b.EndDate >= startDate)
            .Select(b => b.DriverId!.Value)
            .Distinct()
            .ToListAsync();

        var drivers = await _context.Drivers
            .Include(d => d.Status)
            .Where(d => d.IsActive &&
                        d.StatusId == availableStatusId &&
                        !busyDriverIds.Contains(d.Id))
            .OrderBy(d => d.FirstName)
            .ToListAsync();

        return drivers.Select(d => new DriverListDto
        {
            Id = d.Id,
            EmployeeCode = d.EmployeeCode,
            FullName = d.FullName,
            NickName = d.NickName,
            PhoneNumber = d.PhoneNumber,
            StatusName = d.Status?.NameTH,
            StatusId = d.StatusId,
            IsActive = d.IsActive
        }).ToList();
    }
}

public class VehicleBookingService : IVehicleBookingService
{
    private readonly ApplicationDbContext _context;
    private readonly IVehicleService _vehicleService;

    public VehicleBookingService(ApplicationDbContext context, IVehicleService vehicleService)
    {
        _context = context;
        _vehicleService = vehicleService;
    }

    public async Task<List<VehicleBookingListDto>> GetAllAsync(string? searchTerm = null, int? vehicleId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null)
    {
        var query = _context.VehicleBookings
            .Include(b => b.Vehicle)
            .Include(b => b.Driver)
            .Include(b => b.Status)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(b => b.BookingNumber.Contains(searchTerm) ||
                                     b.Destination.Contains(searchTerm) ||
                                     b.BookedByName.Contains(searchTerm));
        }

        if (vehicleId.HasValue)
            query = query.Where(b => b.VehicleId == vehicleId.Value);

        if (statusId.HasValue)
            query = query.Where(b => b.StatusId == statusId.Value);

        if (dateFrom.HasValue)
            query = query.Where(b => b.StartDate >= dateFrom.Value.Date);

        if (dateTo.HasValue)
            query = query.Where(b => b.EndDate <= dateTo.Value.Date);

        var bookings = await query.OrderByDescending(b => b.StartDate).ToListAsync();

        return bookings.Select(b => new VehicleBookingListDto
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            LicensePlate = b.Vehicle?.LicensePlate,
            DriverName = b.Driver != null ? $"{b.Driver.FirstName} {b.Driver.LastName}" : null,
            Destination = b.Destination,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            BookedByName = b.BookedByName,
            StatusName = b.Status?.NameTH,
            StatusId = b.StatusId
        }).ToList();
    }

    public async Task<List<VehicleBookingListDto>> GetMyBookingsAsync(string userId)
    {
        var bookings = await _context.VehicleBookings
            .Include(b => b.Vehicle)
            .Include(b => b.Driver)
            .Include(b => b.Status)
            .Where(b => b.BookedById == userId)
            .OrderByDescending(b => b.StartDate)
            .ToListAsync();

        return bookings.Select(b => new VehicleBookingListDto
        {
            Id = b.Id,
            BookingNumber = b.BookingNumber,
            LicensePlate = b.Vehicle?.LicensePlate,
            DriverName = b.Driver != null ? $"{b.Driver.FirstName} {b.Driver.LastName}" : null,
            Destination = b.Destination,
            StartDate = b.StartDate,
            EndDate = b.EndDate,
            BookedByName = b.BookedByName,
            StatusName = b.Status?.NameTH,
            StatusId = b.StatusId
        }).ToList();
    }

    public async Task<VehicleBookingDto?> GetByIdAsync(int id)
    {
        var booking = await _context.VehicleBookings
            .Include(b => b.Vehicle)
            .Include(b => b.Driver)
            .Include(b => b.TripPurpose)
            .Include(b => b.Status)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null) return null;

        return new VehicleBookingDto
        {
            Id = booking.Id,
            BookingNumber = booking.BookingNumber,
            VehicleId = booking.VehicleId,
            VehicleName = $"{booking.Vehicle?.Brand} {booking.Vehicle?.Model}",
            LicensePlate = booking.Vehicle?.LicensePlate,
            DriverId = booking.DriverId,
            DriverName = booking.Driver != null ? $"{booking.Driver.FirstName} {booking.Driver.LastName}" : null,
            TripPurposeId = booking.TripPurposeId,
            TripPurposeName = booking.TripPurpose?.NameTH,
            TripDescription = booking.TripDescription,
            Destination = booking.Destination,
            StartDate = booking.StartDate,
            StartTime = booking.StartTime,
            EndDate = booking.EndDate,
            EndTime = booking.EndTime,
            PassengerCount = booking.PassengerCount,
            PassengerList = booking.PassengerList,
            BookedById = booking.BookedById,
            BookedByName = booking.BookedByName,
            Department = booking.Department,
            ContactPhone = booking.ContactPhone,
            StatusId = booking.StatusId,
            StatusName = booking.Status?.NameTH,
            ApprovedByName = booking.ApprovedByName,
            ApprovedAt = booking.ApprovedAt,
            RejectionReason = booking.RejectionReason,
            StartMileage = booking.StartMileage,
            EndMileage = booking.EndMileage,
            TotalDistance = booking.TotalDistance,
            Remarks = booking.Remarks,
            CreatedAt = booking.CreatedAt
        };
    }

    public async Task<VehicleBookingDto> CreateAsync(CreateVehicleBookingDto dto, string userId, string userName)
    {
        if (!await IsVehicleAvailableAsync(dto.VehicleId, dto.StartDate, dto.EndDate))
            throw new InvalidOperationException("รถคันนี้ไม่ว่างในช่วงเวลาที่เลือก");

        var pendingStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "PENDING")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var booking = new VehicleBookingEntity
        {
            BookingNumber = await GenerateBookingNumberAsync(),
            VehicleId = dto.VehicleId,
            DriverId = dto.DriverId,
            TripPurposeId = dto.TripPurposeId,
            TripDescription = dto.TripDescription,
            Destination = dto.Destination,
            StartDate = dto.StartDate.Date,
            StartTime = dto.StartTime,
            EndDate = dto.EndDate.Date,
            EndTime = dto.EndTime,
            PassengerCount = dto.PassengerCount,
            PassengerList = dto.PassengerList,
            BookedById = userId,
            BookedByName = userName,
            Department = dto.Department,
            ContactPhone = dto.ContactPhone,
            StatusId = pendingStatusId,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.VehicleBookings.Add(booking);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(booking.Id))!;
    }

    public async Task<VehicleBookingDto> UpdateAsync(UpdateVehicleBookingDto dto, string userId)
    {
        var booking = await _context.VehicleBookings.FindAsync(dto.Id);
        if (booking == null)
            throw new InvalidOperationException("ไม่พบการจอง");

        if (!await IsVehicleAvailableAsync(dto.VehicleId, dto.StartDate, dto.EndDate, dto.Id))
            throw new InvalidOperationException("รถคันนี้ไม่ว่างในช่วงเวลาที่เลือก");

        booking.VehicleId = dto.VehicleId;
        booking.DriverId = dto.DriverId;
        booking.TripPurposeId = dto.TripPurposeId;
        booking.TripDescription = dto.TripDescription;
        booking.Destination = dto.Destination;
        booking.StartDate = dto.StartDate.Date;
        booking.StartTime = dto.StartTime;
        booking.EndDate = dto.EndDate.Date;
        booking.EndTime = dto.EndTime;
        booking.PassengerCount = dto.PassengerCount;
        booking.PassengerList = dto.PassengerList;
        booking.Department = dto.Department;
        booking.ContactPhone = dto.ContactPhone;
        booking.Remarks = dto.Remarks;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(booking.Id))!;
    }

    public async Task<bool> CancelAsync(int id, string userId)
    {
        var booking = await _context.VehicleBookings.FindAsync(id);
        if (booking == null) return false;

        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.StatusId = cancelledStatusId;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ApproveAsync(int id, bool isApproved, string? rejectionReason, string approverId, string approverName)
    {
        var booking = await _context.VehicleBookings.FindAsync(id);
        if (booking == null) return false;

        var statusCode = isApproved ? "APPROVED" : "REJECTED";
        var newStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == statusCode)
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.StatusId = newStatusId;
        booking.ApprovedById = approverId;
        booking.ApprovedByName = approverName;
        booking.ApprovedAt = DateTime.UtcNow;
        booking.RejectionReason = isApproved ? null : rejectionReason;
        booking.UpdatedBy = approverId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> StartTripAsync(int id, decimal startMileage, string userId)
    {
        var booking = await _context.VehicleBookings.FindAsync(id);
        if (booking == null) return false;

        var inProgressStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "IN_PROGRESS")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.StartMileage = startMileage;
        booking.StatusId = inProgressStatusId;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> CompleteTripAsync(CompleteVehicleBookingDto dto, string userId)
    {
        var booking = await _context.VehicleBookings.FindAsync(dto.Id);
        if (booking == null) return false;

        var completedStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "COMPLETED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        booking.EndMileage = dto.EndMileage;
        booking.TotalDistance = booking.StartMileage.HasValue ? dto.EndMileage - booking.StartMileage.Value : null;
        booking.FuelCost = dto.FuelCost;
        booking.OtherCost = dto.OtherCost;
        booking.Remarks = dto.Remarks ?? booking.Remarks;
        booking.StatusId = completedStatusId;
        booking.UpdatedBy = userId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Update vehicle mileage
        await _vehicleService.UpdateMileageAsync(booking.VehicleId, dto.EndMileage, userId);

        return true;
    }

    public async Task<bool> IsVehicleAvailableAsync(int vehicleId, DateTime startDate, DateTime endDate, int? excludeBookingId = null)
    {
        var query = _context.VehicleBookings
            .Where(b => b.VehicleId == vehicleId &&
                        b.StartDate <= endDate.Date &&
                        b.EndDate >= startDate.Date);

        if (excludeBookingId.HasValue)
            query = query.Where(b => b.Id != excludeBookingId.Value);

        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var rejectedStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "REJECTED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        query = query.Where(b => b.StatusId != cancelledStatusId && b.StatusId != rejectedStatusId);

        return !await query.AnyAsync();
    }

    public async Task<string> GenerateBookingNumberAsync()
    {
        var year = DateTime.Now.Year;
        var prefix = $"VB-{year}-";

        var lastBooking = await _context.VehicleBookings
            .Where(b => b.BookingNumber.StartsWith(prefix))
            .OrderByDescending(b => b.BookingNumber)
            .FirstOrDefaultAsync();

        int nextNumber = 1;
        if (lastBooking != null)
        {
            var lastNumber = lastBooking.BookingNumber.Replace(prefix, "");
            if (int.TryParse(lastNumber, out int num))
                nextNumber = num + 1;
        }

        return $"{prefix}{nextNumber:D4}";
    }

    public async Task<List<VehicleCalendarEventDto>> GetCalendarEventsAsync(int? vehicleId = null, DateTime? start = null, DateTime? end = null)
    {
        var query = _context.VehicleBookings
            .Include(b => b.Vehicle)
            .Include(b => b.Driver)
            .Include(b => b.Status)
            .AsQueryable();

        if (vehicleId.HasValue)
            query = query.Where(b => b.VehicleId == vehicleId.Value);

        if (start.HasValue)
            query = query.Where(b => b.EndDate >= start.Value.Date);

        if (end.HasValue)
            query = query.Where(b => b.StartDate <= end.Value.Date);

        // Exclude cancelled bookings
        var cancelledStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.BOOKING_STATUS && r.Code == "CANCELLED")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        query = query.Where(b => b.StatusId != cancelledStatusId);

        var bookings = await query.ToListAsync();

        return bookings.Select(b => new VehicleCalendarEventDto
        {
            Id = b.Id,
            Title = $"{b.Vehicle?.LicensePlate} - {b.Destination}",
            Start = b.StartDate.Date.Add(b.StartTime),
            End = b.EndDate.Date.Add(b.EndTime),
            Color = GetStatusColor(b.Status?.Code),
            VehicleName = $"{b.Vehicle?.Brand} {b.Vehicle?.Model}",
            LicensePlate = b.Vehicle?.LicensePlate,
            DriverName = b.Driver != null ? $"{b.Driver.FirstName} {b.Driver.LastName}" : null,
            BookedByName = b.BookedByName,
            Destination = b.Destination,
            Status = b.Status?.NameTH
        }).ToList();
    }

    private static string GetStatusColor(string? statusCode)
    {
        return statusCode switch
        {
            "PENDING" => "#facc15",     // Yellow
            "APPROVED" => "#22c55e",    // Green
            "IN_PROGRESS" => "#3b82f6", // Blue
            "COMPLETED" => "#a855f7",   // Purple
            "REJECTED" => "#ef4444",    // Red
            _ => "#6b7280"              // Gray
        };
    }
}
