using backend.Data;
using backend.Dtos;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public sealed class DisciplineService(AppDbContext dbContext) : IDisciplineService
{
    public async Task<IReadOnlyList<DisciplineResponse>> GetAllAsync(
        CancellationToken cancellationToken = default) =>
        await dbContext.Disciplines
            .AsNoTracking()
            .OrderBy(item => item.Name)
            .Select(item => new DisciplineResponse(item.Id, item.Name))
            .ToArrayAsync(cancellationToken);
}
