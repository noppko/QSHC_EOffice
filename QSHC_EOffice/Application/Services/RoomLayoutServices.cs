using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Application.DTOs.MeetingRoom;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Entities.MeetingRoom;

namespace QSHC_EOffice.Application.Services;

public class RoomLayoutService : IRoomLayoutService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RoomLayoutService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<RoomLayoutListDto>> GetAllAsync(string? searchTerm = null)
    {
        var query = _context.RoomLayouts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(l => 
                l.LayoutCode.Contains(searchTerm) || 
                l.LayoutName.Contains(searchTerm) ||
                (l.LayoutNameEN != null && l.LayoutNameEN.Contains(searchTerm)));
        }

        var layouts = await query.OrderBy(l => l.DisplayOrder).ToListAsync();
        return _mapper.Map<List<RoomLayoutListDto>>(layouts);
    }

    public async Task<List<RoomLayoutListDto>> GetActiveLayoutsAsync()
    {
        var layouts = await _context.RoomLayouts
            .Where(l => l.IsActive)
            .OrderBy(l => l.DisplayOrder)
            .ToListAsync();

        return _mapper.Map<List<RoomLayoutListDto>>(layouts);
    }

    public async Task<RoomLayoutDto?> GetByIdAsync(int id)
    {
        var layout = await _context.RoomLayouts.FindAsync(id);
        return layout == null ? null : _mapper.Map<RoomLayoutDto>(layout);
    }

    public async Task<RoomLayoutDto> CreateAsync(CreateRoomLayoutDto dto, string userId)
    {
        var layout = _mapper.Map<RoomLayout>(dto);
        layout.CreatedBy = userId;
        layout.CreatedAt = DateTime.UtcNow;
        layout.IsActive = true;

        _context.RoomLayouts.Add(layout);
        await _context.SaveChangesAsync();

        return _mapper.Map<RoomLayoutDto>(layout);
    }

    public async Task<RoomLayoutDto> UpdateAsync(UpdateRoomLayoutDto dto, string userId)
    {
        var layout = await _context.RoomLayouts.FindAsync(dto.Id)
            ?? throw new KeyNotFoundException($"RoomLayout with ID {dto.Id} not found");

        _mapper.Map(dto, layout);
        layout.UpdatedBy = userId;
        layout.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return _mapper.Map<RoomLayoutDto>(layout);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var layout = await _context.RoomLayouts.FindAsync(id);
        if (layout == null) return false;

        // Check if layout is in use
        var inUse = await _context.RoomLayoutSupports.AnyAsync(rls => rls.LayoutId == id) ||
                    await _context.RoomBookings.AnyAsync(rb => rb.LayoutId == id);

        if (inUse)
        {
            // Soft delete
            layout.IsActive = false;
            layout.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            _context.RoomLayouts.Remove(layout);
        }

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsLayoutCodeExistsAsync(string layoutCode, int? excludeId = null)
    {
        var query = _context.RoomLayouts.Where(l => l.LayoutCode == layoutCode);
        if (excludeId.HasValue)
        {
            query = query.Where(l => l.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }

    public async Task<List<LayoutSelectDto>> GetLayoutsForSelectionAsync()
    {
        var layouts = await _context.RoomLayouts
            .Where(l => l.IsActive)
            .OrderBy(l => l.DisplayOrder)
            .ToListAsync();

        return layouts.Select(l => new LayoutSelectDto
        {
            Id = l.Id,
            LayoutCode = l.LayoutCode,
            LayoutName = l.LayoutName,
            IconPath = l.IconPath,
            CapacityPercentage = l.CapacityPercentage,
            MaxCapacity = 0,
            IsSelected = false
        }).ToList();
    }

    public async Task<List<LayoutSelectDto>> GetRoomLayoutsForSelectionAsync(int roomId, int roomCapacity)
    {
        var roomLayouts = await _context.RoomLayoutSupports
            .Include(rls => rls.Layout)
            .Where(rls => rls.RoomId == roomId && rls.Layout!.IsActive)
            .OrderBy(rls => rls.Layout!.DisplayOrder)
            .ToListAsync();

        return roomLayouts.Select(rls => new LayoutSelectDto
        {
            Id = rls.LayoutId,
            LayoutCode = rls.Layout!.LayoutCode,
            LayoutName = rls.Layout.LayoutName,
            IconPath = rls.Layout.IconPath,
            CapacityPercentage = rls.Layout.CapacityPercentage,
            MaxCapacity = rls.MaxCapacity ?? (roomCapacity * rls.Layout.CapacityPercentage / 100),
            IsSelected = false
        }).ToList();
    }
}

public class RoomLayoutSupportService : IRoomLayoutSupportService
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RoomLayoutSupportService(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<RoomLayoutSupportDto>> GetByRoomIdAsync(int roomId)
    {
        var room = await _context.Rooms.FindAsync(roomId);
        var roomCapacity = room?.Capacity ?? 0;

        var supports = await _context.RoomLayoutSupports
            .Include(rls => rls.Layout)
            .Where(rls => rls.RoomId == roomId)
            .OrderBy(rls => rls.Layout!.DisplayOrder)
            .ToListAsync();

        return supports.Select(rls => new RoomLayoutSupportDto
        {
            Id = rls.Id,
            RoomId = rls.RoomId,
            LayoutId = rls.LayoutId,
            LayoutCode = rls.Layout?.LayoutCode,
            LayoutName = rls.Layout?.LayoutName,
            IconPath = rls.Layout?.IconPath,
            MaxCapacity = rls.MaxCapacity,
            DefaultCapacity = roomCapacity * (rls.Layout?.CapacityPercentage ?? 100) / 100,
            Remarks = rls.Remarks
        }).ToList();
    }

    public async Task<RoomLayoutSupportDto> AddLayoutToRoomAsync(CreateRoomLayoutSupportDto dto, string userId)
    {
        var support = new RoomLayoutSupport
        {
            RoomId = dto.RoomId,
            LayoutId = dto.LayoutId,
            MaxCapacity = dto.MaxCapacity,
            Remarks = dto.Remarks,
            CreatedBy = userId,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        _context.RoomLayoutSupports.Add(support);
        await _context.SaveChangesAsync();

        return (await GetByRoomIdAsync(dto.RoomId)).First(rls => rls.LayoutId == dto.LayoutId);
    }

    public async Task<RoomLayoutSupportDto> UpdateRoomLayoutSupportAsync(UpdateRoomLayoutSupportDto dto, string userId)
    {
        var support = await _context.RoomLayoutSupports.FindAsync(dto.Id)
            ?? throw new KeyNotFoundException($"RoomLayoutSupport with ID {dto.Id} not found");

        support.MaxCapacity = dto.MaxCapacity;
        support.Remarks = dto.Remarks;
        support.UpdatedBy = userId;
        support.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByRoomIdAsync(support.RoomId)).First(rls => rls.Id == dto.Id);
    }

    public async Task<bool> RemoveLayoutFromRoomAsync(int roomId, int layoutId)
    {
        var support = await _context.RoomLayoutSupports
            .FirstOrDefaultAsync(rls => rls.RoomId == roomId && rls.LayoutId == layoutId);

        if (support == null) return false;

        _context.RoomLayoutSupports.Remove(support);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task UpdateRoomLayoutsAsync(int roomId, List<int> layoutIds, string userId)
    {
        // Remove existing layout assignments
        var existingLayouts = await _context.RoomLayoutSupports
            .Where(rls => rls.RoomId == roomId)
            .ToListAsync();

        _context.RoomLayoutSupports.RemoveRange(existingLayouts);

        // Add new layout assignments
        foreach (var layoutId in layoutIds)
        {
            var support = new RoomLayoutSupport
            {
                RoomId = roomId,
                LayoutId = layoutId,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };
            _context.RoomLayoutSupports.Add(support);
        }

        await _context.SaveChangesAsync();
    }
}
