using AutoMapper;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Domain.Entities.MeetingRoom;

namespace QSHC_EOffice.Application.Mappings;

public class MeetingRoomProfile : Profile
{
    public MeetingRoomProfile()
    {
        // Room mappings
        CreateMap<Room, RoomDto>()
            .ForMember(dest => dest.RoomTypeName, opt => opt.MapFrom(src => src.RoomType != null ? src.RoomType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<Room, RoomListDto>()
            .ForMember(dest => dest.RoomTypeName, opt => opt.MapFrom(src => src.RoomType != null ? src.RoomType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.EquipmentCount, opt => opt.MapFrom(src => src.RoomEquipments != null ? src.RoomEquipments.Count : 0))
            .ForMember(dest => dest.LayoutCount, opt => opt.MapFrom(src => src.SupportedLayouts != null ? src.SupportedLayouts.Count : 0));
        
        CreateMap<CreateRoomDto, Room>()
            .ForMember(dest => dest.RoomEquipments, opt => opt.Ignore())
            .ForMember(dest => dest.SupportedLayouts, opt => opt.Ignore());
        CreateMap<UpdateRoomDto, Room>()
            .ForMember(dest => dest.RoomEquipments, opt => opt.Ignore())
            .ForMember(dest => dest.SupportedLayouts, opt => opt.Ignore());

        // RoomBooking mappings
        CreateMap<RoomBooking, RoomBookingDto>()
            .ForMember(dest => dest.RoomName, opt => opt.MapFrom(src => src.Room != null ? src.Room.RoomName : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.LayoutName, opt => opt.MapFrom(src => src.Layout != null ? src.Layout.LayoutName : ""));
        
        CreateMap<RoomBooking, RoomBookingListDto>()
            .ForMember(dest => dest.RoomName, opt => opt.MapFrom(src => src.Room != null ? src.Room.RoomName : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""))
            .ForMember(dest => dest.LayoutName, opt => opt.MapFrom(src => src.Layout != null ? src.Layout.LayoutName : ""))
            .ForMember(dest => dest.EquipmentRequestCount, opt => opt.MapFrom(src => src.BookingEquipments != null ? src.BookingEquipments.Count : 0));
        
        CreateMap<CreateRoomBookingDto, RoomBooking>()
            .ForMember(dest => dest.BookingEquipments, opt => opt.Ignore());
        CreateMap<UpdateRoomBookingDto, RoomBooking>()
            .ForMember(dest => dest.BookingEquipments, opt => opt.Ignore());

        // Equipment mappings
        CreateMap<Equipment, EquipmentDto>()
            .ForMember(dest => dest.EquipmentTypeName, opt => opt.MapFrom(src => src.EquipmentType != null ? src.EquipmentType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<Equipment, EquipmentListDto>()
            .ForMember(dest => dest.EquipmentTypeName, opt => opt.MapFrom(src => src.EquipmentType != null ? src.EquipmentType.NameTH : ""))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status != null ? src.Status.NameTH : ""));
        
        CreateMap<CreateEquipmentDto, Equipment>();
        CreateMap<UpdateEquipmentDto, Equipment>();

        // RoomEquipment mappings
        CreateMap<RoomEquipment, RoomEquipmentDto>()
            .ForMember(dest => dest.EquipmentCode, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.EquipmentCode : ""))
            .ForMember(dest => dest.EquipmentName, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.EquipmentName : ""))
            .ForMember(dest => dest.EquipmentTypeName, opt => opt.MapFrom(src => src.Equipment != null && src.Equipment.EquipmentType != null ? src.Equipment.EquipmentType.NameTH : ""))
            .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.Unit : ""));
        
        CreateMap<CreateRoomEquipmentDto, RoomEquipment>();

        // BookingEquipment mappings
        CreateMap<BookingEquipment, BookingEquipmentDto>()
            .ForMember(dest => dest.EquipmentCode, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.EquipmentCode : ""))
            .ForMember(dest => dest.EquipmentName, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.EquipmentName : ""))
            .ForMember(dest => dest.EquipmentTypeName, opt => opt.MapFrom(src => src.Equipment != null && src.Equipment.EquipmentType != null ? src.Equipment.EquipmentType.NameTH : ""))
            .ForMember(dest => dest.Unit, opt => opt.MapFrom(src => src.Equipment != null ? src.Equipment.Unit : ""));
        
        CreateMap<CreateBookingEquipmentDto, BookingEquipment>();

        // RoomLayout mappings
        CreateMap<RoomLayout, RoomLayoutDto>();
        CreateMap<RoomLayout, RoomLayoutListDto>();
        CreateMap<CreateRoomLayoutDto, RoomLayout>();
        CreateMap<UpdateRoomLayoutDto, RoomLayout>();

        // RoomLayoutSupport mappings
        CreateMap<RoomLayoutSupport, RoomLayoutSupportDto>()
            .ForMember(dest => dest.LayoutCode, opt => opt.MapFrom(src => src.Layout != null ? src.Layout.LayoutCode : ""))
            .ForMember(dest => dest.LayoutName, opt => opt.MapFrom(src => src.Layout != null ? src.Layout.LayoutName : ""))
            .ForMember(dest => dest.IconPath, opt => opt.MapFrom(src => src.Layout != null ? src.Layout.IconPath : ""))
            .ForMember(dest => dest.DefaultCapacity, opt => opt.Ignore());
        
        CreateMap<CreateRoomLayoutSupportDto, RoomLayoutSupport>();
    }
}
