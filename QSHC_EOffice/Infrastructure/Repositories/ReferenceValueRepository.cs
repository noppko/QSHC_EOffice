using Microsoft.EntityFrameworkCore;
using QSHC_EOffice.Data;
using QSHC_EOffice.Domain.Entities;
using QSHC_EOffice.Domain.Interfaces;

namespace QSHC_EOffice.Infrastructure.Repositories;

/// <summary>
/// ReferenceValue Repository Implementation
/// </summary>
public class ReferenceValueRepository : Repository<ReferenceValue>, IReferenceValueRepository
{
    public ReferenceValueRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<ReferenceValue?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Parent)
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<ReferenceValue?> GetByCategoryAndCodeAsync(string category, string code, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Parent)
            .FirstOrDefaultAsync(r => r.Category == category && r.Code == code && r.IsActive, cancellationToken);
    }

    public async Task<IEnumerable<ReferenceValue>> GetByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Parent)
            .Where(r => r.Category == category)
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.NameTH)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReferenceValue>> GetActiveByCategoryAsync(string category, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(r => r.Parent)
            .Where(r => r.Category == category && r.IsActive)
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.NameTH)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<ReferenceValue>> GetChildrenAsync(int parentId, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(r => r.ParentId == parentId && r.IsActive)
            .OrderBy(r => r.DisplayOrder)
            .ThenBy(r => r.NameTH)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsDuplicateAsync(string category, string code, int? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(r => r.Category == category && r.Code == code);

        if (excludeId.HasValue)
        {
            query = query.Where(r => r.Id != excludeId.Value);
        }

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<string>> GetAllCategoriesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Where(r => r.IsActive)
            .Select(r => r.Category)
            .Distinct()
            .OrderBy(c => c)
            .ToListAsync(cancellationToken);
    }
}
