using QSHC_EOffice.Domain.Entities;

namespace QSHC_EOffice.Domain.Interfaces;

/// <summary>
/// ReferenceValue Repository Interface
/// </summary>
public interface IReferenceValueRepository : IRepository<ReferenceValue>
{
    /// <summary>
    /// ดึง ReferenceValue ตาม Category และ Code
    /// </summary>
    Task<ReferenceValue?> GetByCategoryAndCodeAsync(string category, string code, CancellationToken cancellationToken = default);

    /// <summary>
    /// ดึง ReferenceValues ทั้งหมดใน Category
    /// </summary>
    Task<IEnumerable<ReferenceValue>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default);

    /// <summary>
    /// ดึง ReferenceValues ที่ Active ใน Category (เรียงตาม DisplayOrder)
    /// </summary>
    Task<IEnumerable<ReferenceValue>> GetActiveByCategoryAsync(string category, CancellationToken cancellationToken = default);

    /// <summary>
    /// ดึง Children ของ ReferenceValue
    /// </summary>
    Task<IEnumerable<ReferenceValue>> GetChildrenAsync(int parentId, CancellationToken cancellationToken = default);

    /// <summary>
    /// ตรวจสอบว่า Category + Code ซ้ำหรือไม่
    /// </summary>
    Task<bool> IsDuplicateAsync(string category, string code, int? excludeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// ดึง Categories ทั้งหมดที่มีในระบบ
    /// </summary>
    Task<IEnumerable<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default);
}
