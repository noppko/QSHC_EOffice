using QSHC_EOffice.Application.DTOs.MeetingRoom;

namespace QSHC_EOffice.Application.Interfaces;

public interface IEquipmentService
{
    Task<List<EquipmentListDto>> GetAllAsync(string? searchTerm = null, int? equipmentTypeId = null, int? statusId = null);
    Task<EquipmentDto?> GetByIdAsync(int id);
    Task<EquipmentDto> CreateAsync(CreateEquipmentDto dto, string userId);
    Task<EquipmentDto> UpdateAsync(UpdateEquipmentDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsEquipmentCodeExistsAsync(string equipmentCode, int? excludeId = null);
    Task<List<EquipmentSelectDto>> GetAvailableEquipmentsAsync();
    Task<List<EquipmentSelectDto>> GetRoomEquipmentsForSelectionAsync(int roomId);
}

public interface IRoomEquipmentService
{
    Task<List<RoomEquipmentDto>> GetByRoomIdAsync(int roomId);
    Task<RoomEquipmentDto> AddEquipmentToRoomAsync(CreateRoomEquipmentDto dto, string userId);
    Task<RoomEquipmentDto> UpdateRoomEquipmentAsync(UpdateRoomEquipmentDto dto, string userId);
    Task<bool> RemoveEquipmentFromRoomAsync(int roomId, int equipmentId);
    Task UpdateRoomEquipmentsAsync(int roomId, List<CreateRoomEquipmentDto> equipments, string userId);
}

public interface IBookingEquipmentService
{
    Task<List<BookingEquipmentDto>> GetByBookingIdAsync(int bookingId);
    Task<BookingEquipmentDto> AddEquipmentToBookingAsync(int bookingId, CreateBookingEquipmentDto dto, string userId);
    Task<bool> RemoveEquipmentFromBookingAsync(int bookingId, int equipmentId);
    Task UpdateBookingEquipmentsAsync(int bookingId, List<CreateBookingEquipmentDto> equipments, string userId);
    Task ApproveEquipmentsAsync(int bookingId, List<UpdateBookingEquipmentDto> approvals, string userId);
}
