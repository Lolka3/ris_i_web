using backend.Dtos;

namespace backend.Services;

public interface IRetakeRequestService
{
    Task<IReadOnlyList<RetakeRequestResponse>> GetAllAsync(
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default);

    Task<RetakeRequestResponse?> GetByIdAsync(
        int id,
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default);

    Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> CreateAsync(
        CreateRetakeRequestRequest input,
        int createdByUserId,
        CancellationToken cancellationToken = default);

    Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> AssignAsync(
        int id,
        int assigneeUserId,
        CancellationToken cancellationToken = default);

    Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ClaimAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken = default);

    Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ChangeStatusAsync(
        int id,
        string status,
        int currentUserId,
        DateOnly? retakeDate,
        TimeOnly? retakeTime,
        string? audience,
        CancellationToken cancellationToken = default);

    Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ResetAssignmentAsync(
        int id,
        CancellationToken cancellationToken = default);
}
