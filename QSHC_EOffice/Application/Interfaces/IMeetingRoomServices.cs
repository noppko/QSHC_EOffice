using QSHC_EOffice.Application.DTOs.MeetingRoom;

namespace QSHC_EOffice.Application.Interfaces;

public interface IRoomService
{
    Task<List<RoomListDto>> GetAllAsync(string? searchTerm = null, int? roomTypeId = null, int? statusId = null);
    Task<RoomDto?> GetByIdAsync(int id);
    Task<RoomDto> CreateAsync(CreateRoomDto dto, string userId);
    Task<RoomDto> UpdateAsync(UpdateRoomDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsRoomCodeExistsAsync(string roomCode, int? excludeId = null);
    Task<List<RoomListDto>> GetAvailableRoomsAsync(DateTime date, TimeSpan startTime, TimeSpan endTime);
    
    // Equipment and Layout management
    Task<List<RoomEquipmentDto>> GetRoomEquipmentsAsync(int roomId);
    Task<List<RoomLayoutSupportDto>> GetRoomLayoutsAsync(int roomId);
}

public interface IRoomBookingService
{
    Task<List<RoomBookingListDto>> GetAllAsync(string? searchTerm = null, int? roomId = null, int? statusId = null, DateTime? dateFrom = null, DateTime? dateTo = null);
    Task<List<RoomBookingListDto>> GetMyBookingsAsync(string userId);
    Task<RoomBookingDto?> GetByIdAsync(int id);
    Task<RoomBookingDto> CreateAsync(CreateRoomBookingDto dto, string userId, string userName);
    Task<RoomBookingDto> UpdateAsync(UpdateRoomBookingDto dto, string userId);
    Task<bool> CancelAsync(int id, string userId);
    Task<bool> ApproveAsync(ApproveBookingDto dto, string approverId, string approverName);
    Task<bool> IsTimeSlotAvailableAsync(int roomId, DateTime date, TimeSpan startTime, TimeSpan endTime, int? excludeBookingId = null);
    Task<List<CalendarEventDto>> GetCalendarEventsAsync(int? roomId = null, DateTime? start = null, DateTime? end = null);
    Task<string> GenerateBookingNumberAsync();
    
    // Equipment requests
    Task<List<BookingEquipmentDto>> GetBookingEquipmentsAsync(int bookingId);
    Task<List<LayoutSelectDto>> GetAvailableLayoutsForRoomAsync(int roomId);
    Task<List<EquipmentSelectDto>> GetAvailableEquipmentsForRoomAsync(int roomId);
}
