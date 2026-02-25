using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Constants;
using QSHC_EOffice.Domain.Entities.MeetingRoom;

namespace QSHC_EOffice.Application.Services;

public class RoomService : IRoomService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IRoomEquipmentService _roomEquipmentService;
    private readonly IRoomLayoutSupportService _roomLayoutSupportService;

    public RoomService(
        ApplicationDbContext context,
        IMapper mapper,
        IRoomEquipmentService roomEquipmentService,
        IRoomLayoutSupportService roomLayoutSupportService)
    {
        _context = context;
        _mapper = mapper;
        _roomEquipmentService = roomEquipmentService;
        _roomLayoutSupportService = roomLayoutSupportService;
    }

    public async Task<List<RoomListDto>> GetAllAsync(string? searchTerm = null, int? roomTypeId = null, int? statusId = null)
    {
        var query = _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Status)
            .Include(r => r.RoomEquipments)
            .Include(r => r.SupportedLayouts)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(r => r.RoomCode.Contains(searchTerm) ||
                                     r.RoomName.Contains(searchTerm) ||
                                     (r.Building != null && r.Building.Contains(searchTerm)));
        }

        if (roomTypeId.HasValue)
            query = query.Where(r => r.RoomTypeId == roomTypeId.Value);

        if (statusId.HasValue)
            query = query.Where(r => r.StatusId == statusId.Value);

        var rooms = await query.OrderBy(r => r.RoomCode).ToListAsync();

        return rooms.Select(r => new RoomListDto
        {
            Id = r.Id,
            RoomCode = r.RoomCode,
            RoomName = r.RoomName,
            Floor = r.Floor,
            Building = r.Building,
            Capacity = r.Capacity,
            RoomTypeName = r.RoomType?.NameTH,
            StatusName = r.Status?.NameTH,
            IsActive = r.IsActive,
            EquipmentCount = r.RoomEquipments.Count,
            LayoutCount = r.SupportedLayouts.Count
        }).ToList();
    }

    public async Task<RoomDto?> GetByIdAsync(int id)
    {
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Status)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (room == null) return null;

        var dto = new RoomDto
        {
            Id = room.Id,
            RoomCode = room.RoomCode,
            RoomName = room.RoomName,
            Description = room.Description,
            Floor = room.Floor,
            Building = room.Building,
            Capacity = room.Capacity,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType?.NameTH,
            StatusId = room.StatusId,
            StatusName = room.Status?.NameTH,
            ImagePath = room.ImagePath,
            Remarks = room.Remarks,
            IsActive = room.IsActive,
            CreatedAt = room.CreatedAt
        };

        // Load equipment and layouts
        dto.Equipments = await _roomEquipmentService.GetByRoomIdAsync(id);
        dto.SupportedLayouts = await _roomLayoutSupportService.GetByRoomIdAsync(id);

        return dto;
    }

    public async Task<RoomDto> CreateAsync(CreateRoomDto dto, string userId)
    {
        var room = new Room
        {
            RoomCode = dto.RoomCode.ToUpper(),
            RoomName = dto.RoomName,
            Description = dto.Description,
            Floor = dto.Floor,
            Building = dto.Building,
            Capacity = dto.Capacity,
            RoomTypeId = dto.RoomTypeId,
            StatusId = dto.StatusId,
            ImagePath = dto.ImagePath,
            BasicEquipment = dto.BasicEquipment,
            Remarks = dto.Remarks,
            IsActive = true,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        // Add equipment assignments
        if (dto.Equipments.Count > 0)
        {
            foreach (var eq in dto.Equipments)
            {
                eq.RoomId = room.Id;
            }
            await _roomEquipmentService.UpdateRoomEquipmentsAsync(room.Id, dto.Equipments, userId);
        }

        // Add layout assignments
        if (dto.SupportedLayoutIds.Count > 0)
        {
            await _roomLayoutSupportService.UpdateRoomLayoutsAsync(room.Id, dto.SupportedLayoutIds, userId);
        }

        return (await GetByIdAsync(room.Id))!;
    }

    public async Task<RoomDto> UpdateAsync(UpdateRoomDto dto, string userId)
    {
        var room = await _context.Rooms.FindAsync(dto.Id);
        if (room == null)
            throw new InvalidOperationException("ไม่พบห้องประชุม");

        room.RoomCode = dto.RoomCode.ToUpper();
        room.RoomName = dto.RoomName;
        room.Description = dto.Description;
        room.Floor = dto.Floor;
        room.Building = dto.Building;
        room.Capacity = dto.Capacity;
        room.RoomTypeId = dto.RoomTypeId;
        room.StatusId = dto.StatusId;
        room.ImagePath = dto.ImagePath;
        room.BasicEquipment = dto.BasicEquipment;
        room.Remarks = dto.Remarks;
        room.IsActive = dto.IsActive;
        room.UpdatedBy = userId;
        room.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Update equipment assignments
        foreach (var eq in dto.Equipments)
        {
            eq.RoomId = room.Id;
        }
        await _roomEquipmentService.UpdateRoomEquipmentsAsync(room.Id, dto.Equipments, userId);

        // Update layout assignments
        await _roomLayoutSupportService.UpdateRoomLayoutsAsync(room.Id, dto.SupportedLayoutIds, userId);

        return (await GetByIdAsync(room.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null) return false;

        // Check if room has bookings
        var hasBookings = await _context.RoomBookings.AnyAsync(b => b.RoomId == id);
        if (hasBookings)
            throw new InvalidOperationException("ไม่สามารถลบห้องประชุมที่มีการจองได้");

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsRoomCodeExistsAsync(string roomCode, int? excludeId = null)
    {
        var query = _context.Rooms.Where(r => r.RoomCode == roomCode.ToUpper());
        if (excludeId.HasValue)
            query = query.Where(r => r.Id != excludeId.Value);

        return await query.AnyAsync();
    }

    public async Task<List<RoomListDto>> GetAvailableRoomsAsync(DateTime date, TimeSpan startTime, TimeSpan endTime)
    {
        // Get rooms with available status
        var availableStatusId = await _context.ReferenceValues
            .Where(r => r.Category == ReferenceCategories.ROOM_STATUS && r.Code == "AVAILABLE")
            .Select(r => r.Id)
            .FirstOrDefaultAsync();

        var bookedRoomIds = await _context.RoomBookings
            .Where(b => b.BookingDate.Date == date.Date &&
                        b.StartTime < endTime &&
                        b.EndTime > startTime)
            .Select(b => b.RoomId)
            .ToListAsync();

        var rooms = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Status)
            .Include(r => r.RoomEquipments)
            .Include(r => r.SupportedLayouts)
            .Where(r => r.IsActive &&
                        r.StatusId == availableStatusId &&
                        !bookedRoomIds.Contains(r.Id))
            .OrderBy(r => r.RoomCode)
            .ToListAsync();

        return rooms.Select(r => new RoomListDto
        {
            Id = r.Id,
            RoomCode = r.RoomCode,
            RoomName = r.RoomName,
            Floor = r.Floor,
            Building = r.Building,
            Capacity = r.Capacity,
            RoomTypeName = r.RoomType?.NameTH,
            StatusName = r.Status?.NameTH,
            IsActive = r.IsActive,
            EquipmentCount = r.RoomEquipments.Count,
            LayoutCount = r.SupportedLayouts.Count
        }).ToList();
    }

    public async Task<List<RoomEquipmentDto>> GetRoomEquipmentsAsync(int roomId)
    {
        return await _roomEquipmentService.GetByRoomIdAsync(roomId);
    }

    public async Task<List<RoomLayoutSupportDto>> GetRoomLayoutsAsync(int roomId)
    {
        return await _roomLayoutSupportService.GetByRoomIdAsync(roomId);
    }
}
