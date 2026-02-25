using AutoMapper;
using QSHC_EOffice.Application.DTOs.Vehicle;
using QSHC_EOffice.Domain.Entities.Vehicle;

namespace QSHC_EOffice.Application.Mappings;

public class VehicleProfile : Profile
{
    public VehicleProfile()
    {
        // Vehicle mappings
        CreateMap<Vehicle, VehicleDto>()
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.NameTH : ""))
            .ForMember(dest => dest.FuelTypeName, opt => opt.MapFrom(src => src.FuelType != null ? src.FuelType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<Vehicle, VehicleListDto>()
            .ForMember(dest => dest.VehicleTypeName, opt => opt.MapFrom(src => src.VehicleType != null ? src.VehicleType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<CreateVehicleDto, Vehicle>();
        CreateMap<UpdateVehicleDto, Vehicle>();

        // Driver mappings
        CreateMap<Driver, DriverDto>()
            .ForMember(dest => dest.TitleName, opt => opt.MapFrom(src => src.Title != null ? src.Title.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{(src.Title != null ? src.Title.NameTH : "")}{src.FirstName} {src.LastName}"));
        
        CreateMap<Driver, DriverListDto>()
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{(src.Title != null ? src.Title.NameTH : "")}{src.FirstName} {src.LastName}"));
        
        CreateMap<CreateDriverDto, Driver>();
        CreateMap<UpdateDriverDto, Driver>();

        // VehicleBooking mappings
        CreateMap<VehicleBooking, VehicleBookingDto>()
            .ForMember(dest => dest.LicensePlate, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.LicensePlate : ""))
            .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src => src.Driver != null ? $"{src.Driver.FirstName} {src.Driver.LastName}" : ""))
            .ForMember(dest => dest.TripPurposeName, opt => opt.MapFrom(src => src.TripPurpose != null ? src.TripPurpose.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<VehicleBooking, VehicleBookingListDto>()
            .ForMember(dest => dest.LicensePlate, opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.LicensePlate : ""))
            .ForMember(dest => dest.DriverName, opt => opt.MapFrom(src => src.Driver != null ? $"{src.Driver.FirstName} {src.Driver.LastName}" : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<CreateVehicleBookingDto, VehicleBooking>();
        CreateMap<UpdateVehicleBookingDto, VehicleBooking>();
    }
}
