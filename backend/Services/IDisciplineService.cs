using backend.Dtos;

namespace backend.Services;

public interface IDisciplineService
{
    Task<IReadOnlyList<DisciplineResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);
}
