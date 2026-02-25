using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Entities.MeetingRoom;

namespace QSHC_EOffice.Application.Services;

public class EquipmentService : IEquipmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public EquipmentService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EquipmentListDto>> GetAllAsync(string? searchTerm = null, int? equipmentTypeId = null, int? statusId = null)
    {
        var query = _context.Equipments
            .Include(e => e.EquipmentType)
            .Include(e => e.Status)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(e => 
                e.EquipmentCode.Contains(searchTerm) || 
                e.EquipmentName.Contains(searchTerm) ||
                (e.Description != null && e.Description.Contains(searchTerm)));
        }

        if (equipmentTypeId.HasValue)
        {
            query = query.Where(e => e.EquipmentTypeId == equipmentTypeId.Value);
        }

        if (statusId.HasValue)
        {
            query = query.Where(e => e.StatusId == statusId.Value);
        }

        var equipments = await query.OrderBy(e => e.EquipmentCode).ToListAsync();
        return _mapper.Map<List<EquipmentListDto>>(equipments);
    }

    public async Task<EquipmentDto?> GetByIdAsync(int id)
    {
        var equipment = await _context.Equipments
            .Include(e => e.EquipmentType)
            .Include(e => e.Status)
            .FirstOrDefaultAsync(e => e.Id == id);

        return equipment == null ? null : _mapper.Map<EquipmentDto>(equipment);
    }

    public async Task<EquipmentDto> CreateAsync(CreateEquipmentDto dto, string userId)
    {
        var equipment = _mapper.Map<Equipment>(dto);
        equipment.CreatedBy = userId;
        equipment.CreatedAt = DateTime.UtcNow;
        equipment.IsActive = true;

        _context.Equipments.Add(equipment);
        await _context.SaveChangesAsync();

        return await GetByIdAsync(equipment.Id) ?? throw new InvalidOperationException("Failed to create equipment");
    }

    public async Task<EquipmentDto> UpdateAsync(UpdateEquipmentDto dto, string userId)
    {
        var equipment = await _context.Equipments.FindAsync(dto.Id)
            ?? throw new KeyNotFoundException($"Equipment with ID {dto.Id} not found");

        _mapper.Map(dto, equipment);
        equipment.UpdatedBy = userId;
        equipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(equipment.Id) ?? throw new InvalidOperationException("Failed to update equipment");
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null) return false;

        // Check if equipment is in use
        var inUse = await _context.RoomEquipments.AnyAsync(re => re.EquipmentId == id) ||
                    await _context.BookingEquipments.AnyAsync(be => be.EquipmentId == id);

        if (inUse)
        {
            // Soft delete - just mark as inactive
            equipment.IsActive = false;
            equipment.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.Equipments.Remove(equipment);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsEquipmentCodeExistsAsync(string equipmentCode, int? excludeId = null)
    {
        var query = _context.Equipments.Where(e => e.EquipmentCode == equipmentCode);
        if (excludeId.HasValue)
        {
            query = query.Where(e => e.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    public async Task<List<EquipmentSelectDto>> GetAvailableEquipmentsAsync()
    {
        var equipments = await _context.Equipments
            .Include(e => e.EquipmentType)
            .Where(e => e.IsActive)
            .OrderBy(e => e.EquipmentCode)
            .ToListAsync();

        return equipments.Select(e => new EquipmentSelectDto
        {
            Id = e.Id,
            EquipmentCode = e.EquipmentCode,
            EquipmentName = e.EquipmentName,
            EquipmentTypeName = e.EquipmentType?.NameTH,
            AvailableQuantity = e.AvailableQuantity,
            Unit = e.Unit,
            IsSelected = false,
            RequestedQuantity = 0
        }).ToList();
    }

    public async Task<List<EquipmentSelectDto>> GetRoomEquipmentsForSelectionAsync(int roomId)
    {
        var roomEquipments = await _context.RoomEquipments
            .Include(re => re.Equipment)
            .ThenInclude(e => e!.EquipmentType)
            .Where(re => re.RoomId == roomId && re.Equipment!.IsActive)
            .ToListAsync();

        return roomEquipments.Select(re => new EquipmentSelectDto
        {
            Id = re.EquipmentId,
            EquipmentCode = re.Equipment!.EquipmentCode,
            EquipmentName = re.Equipment.EquipmentName,
            EquipmentTypeName = re.Equipment.EquipmentType?.NameTH,
            AvailableQuantity = re.Quantity,
            Unit = re.Equipment.Unit,
            IsSelected = false,
            RequestedQuantity = 0
        }).ToList();
    }
}

public class RoomEquipmentService : IRoomEquipmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RoomEquipmentService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<RoomEquipmentDto>> GetByRoomIdAsync(int roomId)
    {
        var roomEquipments = await _context.RoomEquipments
            .Include(re => re.Equipment)
            .ThenInclude(e => e!.EquipmentType)
            .Where(re => re.RoomId == roomId)
            .ToListAsync();

        return roomEquipments.Select(re => new RoomEquipmentDto
        {
            Id = re.Id,
            RoomId = re.RoomId,
            EquipmentId = re.EquipmentId,
            EquipmentCode = re.Equipment?.EquipmentCode,
            EquipmentName = re.Equipment?.EquipmentName,
            EquipmentTypeName = re.Equipment?.EquipmentType?.NameTH,
            Quantity = re.Quantity,
            Unit = re.Equipment?.Unit,
            Remarks = re.Remarks
        }).ToList();
    }

    public async Task<RoomEquipmentDto> AddEquipmentToRoomAsync(CreateRoomEquipmentDto dto, string userId)
    {
        var roomEquipment = new RoomEquipment
        {
            RoomId = dto.RoomId,
            EquipmentId = dto.EquipmentId,
            Quantity = dto.Quantity,
            Remarks = dto.Remarks,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.RoomEquipments.Add(roomEquipment);
        await _context.SaveChangesAsync();

        return (await GetByRoomIdAsync(dto.RoomId)).First(re => re.EquipmentId == dto.EquipmentId);
    }

    public async Task<RoomEquipmentDto> UpdateRoomEquipmentAsync(UpdateRoomEquipmentDto dto, string userId)
    {
        var roomEquipment = await _context.RoomEquipments.FindAsync(dto.Id)
            ?? throw new KeyNotFoundException($"RoomEquipment with ID {dto.Id} not found");

        roomEquipment.Quantity = dto.Quantity;
        roomEquipment.Remarks = dto.Remarks;
        roomEquipment.UpdatedBy = userId;
        roomEquipment.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByRoomIdAsync(roomEquipment.RoomId)).First(re => re.Id == dto.Id);
    }

    public async Task<bool> RemoveEquipmentFromRoomAsync(int roomId, int equipmentId)
    {
        var roomEquipment = await _context.RoomEquipments
            .FirstOrDefaultAsync(re => re.RoomId == roomId && re.EquipmentId == equipmentId);

        if (roomEquipment == null) return false;

        _context.RoomEquipments.Remove(roomEquipment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task UpdateRoomEquipmentsAsync(int roomId, List<CreateRoomEquipmentDto> equipments, string userId)
    {
        // Remove existing equipment assignments
        var existingEquipments = await _context.RoomEquipments
            .Where(re => re.RoomId == roomId)
            .ToListAsync();

        _context.RoomEquipments.RemoveRange(existingEquipments);

        // Add new equipment assignments
        foreach (var dto in equipments.Where(e => e.Quantity > 0))
        {
            var roomEquipment = new RoomEquipment
            {
                RoomId = roomId,
                EquipmentId = dto.EquipmentId,
                Quantity = dto.Quantity,
                Remarks = dto.Remarks,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.RoomEquipments.Add(roomEquipment);
        }

        await _context.SaveChangesAsync();
    }
}

public class BookingEquipmentService : IBookingEquipmentService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public BookingEquipmentService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<BookingEquipmentDto>> GetByBookingIdAsync(int bookingId)
    {
        var bookingEquipments = await _context.BookingEquipments
            .Include(be => be.Equipment)
            .ThenInclude(e => e!.EquipmentType)
            .Where(be => be.BookingId == bookingId)
            .ToListAsync();

        return bookingEquipments.Select(be => new BookingEquipmentDto
        {
            Id = be.Id,
            BookingId = be.BookingId,
            EquipmentId = be.EquipmentId,
            EquipmentCode = be.Equipment?.EquipmentCode,
            EquipmentName = be.Equipment?.EquipmentName,
            EquipmentTypeName = be.Equipment?.EquipmentType?.NameTH,
            RequestedQuantity = be.RequestedQuantity,
            ApprovedQuantity = be.ApprovedQuantity,
            Unit = be.Equipment?.Unit,
            Remarks = be.Remarks
        }).ToList();
    }

    public async Task<BookingEquipmentDto> AddEquipmentToBookingAsync(int bookingId, CreateBookingEquipmentDto dto, string userId)
    {
        var bookingEquipment = new BookingEquipment
        {
            BookingId = bookingId,
            EquipmentId = dto.EquipmentId,
            RequestedQuantity = dto.RequestedQuantity,
            Remarks = dto.Remarks,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.BookingEquipments.Add(bookingEquipment);
        await _context.SaveChangesAsync();

        return (await GetByBookingIdAsync(bookingId)).First(be => be.EquipmentId == dto.EquipmentId);
    }

    public async Task<bool> RemoveEquipmentFromBookingAsync(int bookingId, int equipmentId)
    {
        var bookingEquipment = await _context.BookingEquipments
            .FirstOrDefaultAsync(be => be.BookingId == bookingId && be.EquipmentId == equipmentId);

        if (bookingEquipment == null) return false;

        _context.BookingEquipments.Remove(bookingEquipment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task UpdateBookingEquipmentsAsync(int bookingId, List<CreateBookingEquipmentDto> equipments, string userId)
    {
        // Remove existing equipment requests
        var existingEquipments = await _context.BookingEquipments
            .Where(be => be.BookingId == bookingId)
            .ToListAsync();

        _context.BookingEquipments.RemoveRange(existingEquipments);

        // Add new equipment requests
        foreach (var dto in equipments.Where(e => e.RequestedQuantity > 0))
        {
            var bookingEquipment = new BookingEquipment
            {
                BookingId = bookingId,
                EquipmentId = dto.EquipmentId,
                RequestedQuantity = dto.RequestedQuantity,
                Remarks = dto.Remarks,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.BookingEquipments.Add(bookingEquipment);
        }

        await _context.SaveChangesAsync();
    }

    public async Task ApproveEquipmentsAsync(int bookingId, List<UpdateBookingEquipmentDto> approvals, string userId)
    {
        foreach (var approval in approvals)
        {
            var bookingEquipment = await _context.BookingEquipments
                .FirstOrDefaultAsync(be => be.BookingId == bookingId && be.EquipmentId == approval.EquipmentId);

            if (bookingEquipment != null)
            {
                bookingEquipment.ApprovedQuantity = approval.ApprovedQuantity;
                bookingEquipment.Remarks = approval.Remarks;
                bookingEquipment.UpdatedBy = userId;
                bookingEquipment.UpdatedAt = DateTime.UtcNow;
            }
        }

        await _context.SaveChangesAsync();
    }
}
