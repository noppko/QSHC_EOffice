using QSHC_EOffice.Application.DTOs.MeetingRoom;

namespace QSHC_EOffice.Application.Interfaces;

public interface IRoomLayoutService
{
    Task<List<RoomLayoutListDto>> GetAllAsync(string? searchTerm = null);
    Task<List<RoomLayoutListDto>> GetActiveLayoutsAsync();
    Task<RoomLayoutDto?> GetByIdAsync(int id);
    Task<RoomLayoutDto> CreateAsync(CreateRoomLayoutDto dto, string userId);
    Task<RoomLayoutDto> UpdateAsync(UpdateRoomLayoutDto dto, string userId);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsLayoutCodeExistsAsync(string layoutCode, int? excludeId = null);
    Task<List<LayoutSelectDto>> GetLayoutsForSelectionAsync();
    Task<List<LayoutSelectDto>> GetRoomLayoutsForSelectionAsync(int roomId, int roomCapacity);
}

public interface IRoomLayoutSupportService
{
    Task<List<RoomLayoutSupportDto>> GetByRoomIdAsync(int roomId);
    Task<RoomLayoutSupportDto> AddLayoutToRoomAsync(CreateRoomLayoutSupportDto dto, string userId);
    Task<RoomLayoutSupportDto> UpdateRoomLayoutSupportAsync(UpdateRoomLayoutSupportDto dto, string userId);
    Task<bool> RemoveLayoutFromRoomAsync(int roomId, int layoutId);
    Task UpdateRoomLayoutsAsync(int roomId, List<int> layoutIds, string userId);
}
