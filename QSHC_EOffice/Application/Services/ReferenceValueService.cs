using AutoMapper;
using QSHC_EOffice.Application.DTOs;
using QSHC_EOffice.Application.Interfaces;
using QSHC_EOffice.Domain.Entities;
using QSHC_EOffice.Domain.Interfaces;

namespace QSHC_EOffice.Application.Services;

/// <summary>
/// ReferenceValue Service Implementation
/// </summary>
public class ReferenceValueService : IReferenceValueService
{
    private readonly IReferenceValueRepository _repository;
    private readonly IMapper _mapper;

    public ReferenceValueService(IReferenceValueRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ReferenceValueDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        return entity != null ? _mapper.Map<ReferenceValueDto>(entity) : null;
    }

    public async Task<ReferenceValueDto?> GetByCategoryAndCodeAsync(string category, string code, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByCategoryAndCodeAsync(category, code, cancellationToken);
        return entity != null ? _mapper.Map<ReferenceValueDto>(entity) : null;
    }

    public async Task<IEnumerable<ReferenceValueDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetAllActiveAsync(cancellationToken);
        return _mapper.Map<IEnumerable<ReferenceValueDto>>(entities);
    }

    public async Task<IEnumerable<ReferenceValueDto>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetActiveByCategoryAsync(category, cancellationToken);
        return _mapper.Map<IEnumerable<ReferenceValueDto>>(entities);
    }

    public async Task<IEnumerable<ReferenceValueSelectDto>> GetSelectListByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetActiveByCategoryAsync(category, cancellationToken);
        return _mapper.Map<IEnumerable<ReferenceValueSelectDto>>(entities);
    }

    public async Task<IEnumerable<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _repository.GetAllCategoriesAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReferenceValueDto>> GetChildrenAsync(int parentId, CancellationToken cancellationToken = default)
    {
        var entities = await _repository.GetChildrenAsync(parentId, cancellationToken);
        return _mapper.Map<IEnumerable<ReferenceValueDto>>(entities);
    }

    public async Task<ReferenceValueDto> CreateAsync(CreateReferenceValueDto dto, string createdBy, CancellationToken cancellationToken = default)
    {
        var entity = _mapper.Map<ReferenceValue>(dto);
        entity.CreatedBy = createdBy;
        entity.CreatedAt = DateTime.UtcNow;

        var created = await _repository.AddAsync(entity, cancellationToken);
        return _mapper.Map<ReferenceValueDto>(created);
    }

    public async Task<ReferenceValueDto> UpdateAsync(UpdateReferenceValueDto dto, string updatedBy, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(dto.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"ReferenceValue with Id {dto.Id} not found.");

        // ตรวจสอบว่าเป็น System data ไหม
        if (entity.IsSystem)
        {
            throw new InvalidOperationException("Cannot modify system reference value.");
        }

        _mapper.Map(dto, entity);
        entity.UpdatedBy = updatedBy;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);
        return _mapper.Map<ReferenceValueDto>(entity);
    }

    public async Task DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new KeyNotFoundException($"ReferenceValue with Id {id} not found.");

        if (entity.IsSystem)
        {
            throw new InvalidOperationException("Cannot delete system reference value.");
        }

        await _repository.SoftDeleteAsync(id, deletedBy, cancellationToken);
    }

    public async Task<bool> RestoreAsync(int id, string restoredBy, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null) return false;

        entity.IsActive = true;
        entity.UpdatedBy = restoredBy;
        entity.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(entity, cancellationToken);
        return true;
    }

    public async Task<bool> IsDuplicateAsync(string category, string code, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        return await _repository.IsDuplicateAsync(category, code, excludeId, cancellationToken);
    }

    public async Task<bool> CanDeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _repository.GetByIdAsync(id, cancellationToken);
        if (entity == null) return false;

        // ไม่สามารถลบ System data
        if (entity.IsSystem) return false;

        // ตรวจสอบว่ามี Children หรือไม่
        var children = await _repository.GetChildrenAsync(id, cancellationToken);
        if (children.Any()) return false;

        return true;
    }
}
