using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public enum RequestChangeResult
{
    Success,
    NotFound,
    Conflict,
    InvalidReference,
    Forbidden
}

public sealed class RetakeRequestService(AppDbContext dbContext) : IRetakeRequestService
{
    public async Task<IReadOnlyList<RetakeRequestResponse>> GetAllAsync(
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var requests = await (await GetVisibleRequestsAsync(
                currentUserId,
                currentUserRole,
                cancellationToken))
            .Include(item => item.Discipline)
            .OrderBy(item => item.Id)
            .ToArrayAsync(cancellationToken);
        return requests.Select(ToResponse).ToArray();
    }

    private async Task<IQueryable<RetakeRequest>> GetVisibleRequestsAsync(
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken)
    {
        var requests = dbContext.RetakeRequests.AsNoTracking();

        switch (currentUserRole)
        {
            case "Student":
                return requests.Where(item => item.CreatedByUserId == currentUserId);
            case "Teacher":
                var disciplineId = await dbContext.Users
                    .AsNoTracking()
                    .Where(item => item.Id == currentUserId && item.Role == "Teacher")
                    .Select(item => item.DisciplineId)
                    .SingleOrDefaultAsync(cancellationToken);
                if (disciplineId is null)
                {
                    throw new InvalidOperationException(
                        $"Teacher {currentUserId} has no assigned discipline.");
                }

                return requests.Where(item => item.DisciplineId == disciplineId);
            case "HeadOfDepartment":
            case "Admin":
                return requests;
            default:
                throw new ArgumentException(
                    $"Unsupported request-list role '{currentUserRole}'.");
        }
    }

    public async Task<RetakeRequestResponse?> GetByIdAsync(
        int id,
        int currentUserId,
        string currentUserRole,
        CancellationToken cancellationToken = default)
    {
        var request = await (await GetVisibleRequestsAsync(
                currentUserId,
                currentUserRole,
                cancellationToken))
            .Include(item => item.Discipline)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return request is null ? null : ToResponse(request);
    }

    public async Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> CreateAsync(
        CreateRetakeRequestRequest input,
        int createdByUserId,
        CancellationToken cancellationToken = default)
    {
        var discipline = await dbContext.Disciplines
            .SingleOrDefaultAsync(item => item.Id == input.DisciplineId, cancellationToken);
        if (discipline is null ||
            !await dbContext.Users.AnyAsync(
                item => item.Id == createdByUserId, cancellationToken))
        {
            return (RequestChangeResult.InvalidReference, null);
        }

        var request = new RetakeRequest
        {
            Title = input.Title.Trim(),
            DisciplineId = input.DisciplineId,
            Discipline = discipline,
            Description = input.Description.Trim(),
            CreatedByUserId = createdByUserId
        };
        dbContext.RetakeRequests.Add(request);
        await dbContext.SaveChangesAsync(cancellationToken);

        return (RequestChangeResult.Success, ToResponse(request));
    }

    public async Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> AssignAsync(
        int id,
        int assigneeUserId,
        CancellationToken cancellationToken = default)
    {
        var request = await dbContext.RetakeRequests
            .Include(item => item.Discipline)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (request is null)
        {
            return (RequestChangeResult.NotFound, null);
        }

        if (request.Status != "New" ||
            request.AssigneeUserId is not null && request.AssigneeUserId != assigneeUserId)
        {
            return (RequestChangeResult.Conflict, null);
        }

        var assignee = await dbContext.Users
            .SingleOrDefaultAsync(item => item.Id == assigneeUserId, cancellationToken);
        if (assignee is null)
        {
            return (RequestChangeResult.InvalidReference, null);
        }

        if (assignee.Role != "Teacher")
        {
            return (RequestChangeResult.Forbidden, null);
        }

        if (assignee.DisciplineId != request.DisciplineId)
        {
            return (RequestChangeResult.Forbidden, null);
        }

        request.AssigneeUserId = assigneeUserId;
        await dbContext.SaveChangesAsync(cancellationToken);
        return (RequestChangeResult.Success, ToResponse(request));
    }

    public async Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ClaimAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken = default)
    {
        var request = await dbContext.RetakeRequests
            .Include(item => item.Discipline)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (request is null)
        {
            return (RequestChangeResult.NotFound, null);
        }

        if (request.Status != "New" || request.AssigneeUserId is not null)
        {
            return (RequestChangeResult.Conflict, null);
        }

        var teacher = await dbContext.Users
            .SingleOrDefaultAsync(item => item.Id == currentUserId, cancellationToken);
        if (teacher is null)
        {
            return (RequestChangeResult.InvalidReference, null);
        }

        if (teacher.Role != "Teacher" || teacher.DisciplineId != request.DisciplineId)
        {
            return (RequestChangeResult.Forbidden, null);
        }

        request.AssigneeUserId = currentUserId;
        await dbContext.SaveChangesAsync(cancellationToken);
        return (RequestChangeResult.Success, ToResponse(request));
    }

    public async Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ChangeStatusAsync(
        int id,
        string status,
        int currentUserId,
        DateOnly? retakeDate,
        TimeOnly? retakeTime,
        string? audience,
        CancellationToken cancellationToken = default)
    {
        var request = await dbContext.RetakeRequests
            .Include(item => item.Discipline)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (request is null)
        {
            return (RequestChangeResult.NotFound, null);
        }

        var currentUser = await dbContext.Users
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == currentUserId, cancellationToken);
        if (currentUser is null)
        {
            return (RequestChangeResult.InvalidReference, null);
        }

        if (status == "Cancelled" &&
            currentUser.Role == "Student" &&
            request.CreatedByUserId == currentUserId)
        {
            if (request.Status is not ("New" or "InProgress"))
            {
                return (RequestChangeResult.Conflict, null);
            }

            request.Status = "Cancelled";
            await dbContext.SaveChangesAsync(cancellationToken);
            return (RequestChangeResult.Success, ToResponse(request));
        }

        if (currentUser.Role != "Teacher" ||
            currentUser.DisciplineId != request.DisciplineId ||
            request.AssigneeUserId != currentUserId)
        {
            return (RequestChangeResult.Forbidden, null);
        }

        switch (status)
        {
            case "InProgress" when request.Status == "New":
                request.RetakeDate = retakeDate;
                request.RetakeTime = retakeTime;
                request.Audience = audience?.Trim();
                break;
            case "Closed" when request.Status == "InProgress":
                break;
            case "Cancelled" when request.Status is "New" or "InProgress":
                break;
            default:
                return (RequestChangeResult.Conflict, null);
        }

        request.Status = status;
        await dbContext.SaveChangesAsync(cancellationToken);
        return (RequestChangeResult.Success, ToResponse(request));
    }

    public async Task<(RequestChangeResult Result, RetakeRequestResponse? Request)> ResetAssignmentAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var request = await dbContext.RetakeRequests
            .Include(item => item.Discipline)
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (request is null)
        {
            return (RequestChangeResult.NotFound, null);
        }

        if (request.Status != "InProgress" || request.AssigneeUserId is null)
        {
            return (RequestChangeResult.Conflict, null);
        }

        request.Status = "New";
        request.AssigneeUserId = null;
        request.RetakeDate = null;
        request.RetakeTime = null;
        request.Audience = null;
        await dbContext.SaveChangesAsync(cancellationToken);
        return (RequestChangeResult.Success, ToResponse(request));
    }

    private static RetakeRequestResponse ToResponse(RetakeRequest request) =>
        new(
            request.Id,
            request.Number,
            request.Title,
            request.DisciplineId,
            request.Discipline.Name,
            request.Description,
            request.Status,
            request.AssigneeUserId,
            request.RetakeDate,
            request.RetakeTime,
            request.Audience,
            request.CreatedAt,
            request.CreatedByUserId);
}
