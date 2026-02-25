using QSHC_EOffice.Application.DTOs.Vehicle;

namespace QSHC_EOffice.Application.Interfaces;

public interface IVehicleService
{
    Task<List<VehicleListDto>> GetAllAsync(string? searchTerm = null, int? vehicleTypeId = null, int? statusId = null);
    Task<VehicleDto?> GetByIdAsync(int id);
    Task<VehicleDto> CreateAsync(CreateVehicleDto dto, string userId);
    Task<VehicleDto> UpdateAsync(UpdateVehicleDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsLicensePlateExistsAsync(string licensePlate, int? excludeId = null);
    Task<List<VehicleListDto>> GetAvailableVehiclesAsync(DateTime startDate, DateTime endDate);
    Task<bool> UpdateMileageAsync(int vehicleId, decimal mileage, string userId);
}

public interface IDriverService
{
    Task<List<DriverListDto>> GetAllAsync(string? searchTerm = null, int? statusId = null);
    Task<DriverDto?> GetByIdAsync(int id);
    Task<DriverDto> CreateAsync(CreateDriverDto dto, string userId);
    Task<DriverDto> UpdateAsync(UpdateDriverDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsEmployeeCodeExistsAsync(string employeeCode, int? excludeId = null);
    Task<List<DriverListDto>> GetAvailableDriversAsync(DateTime startDate, DateTime endDate);
}

public interface IVehicleBookingService
{
    Task<List<VehicleBookingListDto>> GetAllAsync(string? searchTerm = null, int? vehicleId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null);
    Task<List<VehicleBookingListDto>> GetMyBookingsAsync(string userId);
    Task<VehicleBookingDto?> GetByIdAsync(int id);
    Task<VehicleBookingDto> CreateAsync(CreateVehicleBookingDto dto, string userId, string userName);
    Task<VehicleBookingDto> UpdateAsync(UpdateVehicleBookingDto dto, string userId);
    Task<bool> CancelAsync(int id, string userId);
    Task<bool> ApproveAsync(int id, bool isApproved, string? rejectionReason, string approverId, string approverName);
    Task<bool> StartTripAsync(int id, decimal startMileage, string userId);
    Task<bool> CompleteTripAsync(CompleteVehicleBookingDto dto, string userId);
    Task<bool> IsVehicleAvailableAsync(int vehicleId, DateTime startDate, DateTime endDate, int? excludeBookingId = null);
    Task<string> GenerateBookingNumberAsync();
    Task<List<VehicleCalendarEventDto>> GetCalendarEventsAsync(int? vehicleId = null, DateTime? start = null, DateTime? end = null);
}
