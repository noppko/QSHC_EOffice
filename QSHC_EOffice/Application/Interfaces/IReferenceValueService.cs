using QSHC_EOffice.Application.DTOs;

namespace QSHC_EOffice.Application.Interfaces;

/// <summary>
/// ReferenceValue Service Interface
/// </summary>
public interface IReferenceValueService
{
    // Query Methods
    Task<ReferenceValueDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ReferenceValueDto?> GetByCategoryAndCodeAsync(string category, string code, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReferenceValueDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReferenceValueDto>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<ReferenceValueSelectDto>> GetSelectListByCategoryAsync(string category, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ReferenceValueDto>> GetChildrenAsync(int parentId, CancellationToken cancellationToken = default);

    // Command Methods
    Task<ReferenceValueDto> CreateAsync(CreateReferenceValueDto dto, string createdBy, CancellationToken cancellationToken = default);
    Task<ReferenceValueDto> UpdateAsync(UpdateReferenceValueDto dto, string updatedBy, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, string deletedBy, CancellationToken cancellationToken = default);
    Task<bool> RestoreAsync(int id, string restoredBy, CancellationToken cancellationToken = default);

    // Validation
    Task<bool> IsDuplicateAsync(string category, string code, int? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> CanDeleteAsync(int id, CancellationToken cancellationToken = default);
}
