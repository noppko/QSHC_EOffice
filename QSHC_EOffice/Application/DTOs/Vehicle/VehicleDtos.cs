using Microsoft.AspNetCore.Mvc.Rendering;

namespace QSHC_EOffice.Application.DTOs.Vehicle;

#region Vehicle DTOs

public class VehicleDto
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int? Year { get; set; }
    public int VehicleTypeId { get; set; }
    public string? VehicleTypeName { get; set; }
    public int FuelTypeId { get; set; }
    public string? FuelTypeName { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public int SeatCapacity { get; set; }
    public decimal CurrentMileage { get; set; }
    public DateTime? RegistrationExpiryDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public string? ImagePath { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class VehicleListDto
{
    public int Id { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string BrandModel => $"{Brand} {Model}";
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? VehicleTypeName { get; set; }
    public int SeatCapacity { get; set; }
    public string? StatusName { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; }
}

public class CreateVehicleDto
{
    public string LicensePlate { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string? Color { get; set; }
    public int? Year { get; set; }
    public int VehicleTypeId { get; set; }
    public int FuelTypeId { get; set; }
    public int StatusId { get; set; }
    public int SeatCapacity { get; set; }
    public decimal CurrentMileage { get; set; }
    public DateTime? RegistrationExpiryDate { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public string? ImagePath { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateVehicleDto : CreateVehicleDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
}

#endregion

#region Driver DTOs

public class DriverDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public int? TitleId { get; set; }
    public string? TitleName { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
    public string? NickName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? LicenseNumber { get; set; }
    public string? LicenseType { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? ImagePath { get; set; }
    public bool IsActive { get; set; }
}

public class DriverListDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? NickName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? StatusName { get; set; }
    public int StatusId { get; set; }
    public bool IsActive { get; set; }
}

public class CreateDriverDto
{
    public string EmployeeCode { get; set; } = string.Empty;
    public int? TitleId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? NickName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? LicenseNumber { get; set; }
    public string? LicenseType { get; set; }
    public DateTime? LicenseExpiryDate { get; set; }
    public int StatusId { get; set; }
    public string? ImagePath { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateDriverDto : CreateDriverDto
{
    public int Id { get; set; }
    public bool IsActive { get; set; } = true;
}

#endregion

#region VehicleBooking DTOs

public class VehicleBookingDto
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public int VehicleId { get; set; }
    public string? VehicleName { get; set; }
    public string? LicensePlate { get; set; }
    public int? DriverId { get; set; }
    public string? DriverName { get; set; }
    public int TripPurposeId { get; set; }
    public string? TripPurposeName { get; set; }
    public string TripDescription { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public DateTime EndDate { get; set; }
    public TimeSpan EndTime { get; set; }
    public int PassengerCount { get; set; }
    public string? PassengerList { get; set; }
    public string BookedById { get; set; } = string.Empty;
    public string BookedByName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public string? ContactPhone { get; set; }
    public int StatusId { get; set; }
    public string? StatusName { get; set; }
    public string? ApprovedByName { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public decimal? StartMileage { get; set; }
    public decimal? EndMileage { get; set; }
    public decimal? TotalDistance { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class VehicleBookingListDto
{
    public int Id { get; set; }
    public string BookingNumber { get; set; } = string.Empty;
    public string? LicensePlate { get; set; }
    public string? DriverName { get; set; }
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string BookedByName { get; set; } = string.Empty;
    public string? StatusName { get; set; }
    public int StatusId { get; set; }
}

public class CreateVehicleBookingDto
{
    public int VehicleId { get; set; }
    public int? DriverId { get; set; }
    public int TripPurposeId { get; set; }
    public string TripDescription { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public DateTime EndDate { get; set; }
    public TimeSpan EndTime { get; set; }
    public int PassengerCount { get; set; }
    public string? PassengerList { get; set; }
    public string? Department { get; set; }
    public string? ContactPhone { get; set; }
    public string? Remarks { get; set; }
}

public class UpdateVehicleBookingDto : CreateVehicleBookingDto
{
    public int Id { get; set; }
}

public class CompleteVehicleBookingDto
{
    public int Id { get; set; }
    public decimal EndMileage { get; set; }
    public decimal? FuelCost { get; set; }
    public decimal? OtherCost { get; set; }
    public string? Remarks { get; set; }
}

#endregion

#region Calendar DTOs

public class VehicleCalendarEventDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    public string? Color { get; set; }
    public string? VehicleName { get; set; }
    public string? LicensePlate { get; set; }
    public string? DriverName { get; set; }
    public string? BookedByName { get; set; }
    public string? Destination { get; set; }
    public string? Status { get; set; }
}

public class VehicleBookingCalendarViewModel
{
    public List<VehicleCalendarEventDto> Events { get; set; } = new();
    public List<VehicleListDto> Vehicles { get; set; } = new();
    public int? SelectedVehicleId { get; set; }
}

#endregion

#region ViewModels

public class VehicleIndexViewModel
{
    public List<VehicleListDto> Vehicles { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? VehicleTypeFilter { get; set; }
    public int? StatusFilter { get; set; }
    public SelectList? VehicleTypes { get; set; }
    public SelectList? Statuses { get; set; }
}

public class VehicleFormViewModel
{
    public CreateVehicleDto? CreateDto { get; set; }
    public UpdateVehicleDto? UpdateDto { get; set; }
    public SelectList? VehicleTypes { get; set; }
    public SelectList? FuelTypes { get; set; }
    public SelectList? Statuses { get; set; }
    public bool IsEdit { get; set; }
}

public class DriverIndexViewModel
{
    public List<DriverListDto> Drivers { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? StatusFilter { get; set; }
    public SelectList? Statuses { get; set; }
}

public class DriverFormViewModel
{
    public CreateDriverDto? CreateDto { get; set; }
    public UpdateDriverDto? UpdateDto { get; set; }
    public SelectList? Titles { get; set; }
    public SelectList? Statuses { get; set; }
    public bool IsEdit { get; set; }
}

public class VehicleBookingIndexViewModel
{
    public List<VehicleBookingListDto> Bookings { get; set; } = new();
    public string? SearchTerm { get; set; }
    public int? VehicleFilter { get; set; }
    public int? StatusFilter { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public SelectList? Vehicles { get; set; }
    public SelectList? Statuses { get; set; }
}

public class VehicleBookingFormViewModel
{
    public CreateVehicleBookingDto? CreateDto { get; set; }
    public UpdateVehicleBookingDto? UpdateDto { get; set; }
    public SelectList? Vehicles { get; set; }
    public SelectList? Drivers { get; set; }
    public SelectList? TripPurposes { get; set; }
    public bool IsEdit { get; set; }
}

#endregion
