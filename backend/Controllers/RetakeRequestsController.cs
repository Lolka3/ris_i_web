using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/retake-requests")]
public sealed class RetakeRequestsController : ControllerBase
{
    private readonly IRetakeRequestService _service;

    public RetakeRequestsController(IRetakeRequestService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Student,Teacher,HeadOfDepartment,Admin")]
    public async Task<ActionResult<IReadOnlyList<RetakeRequestResponse>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await _service.GetAllAsync(
            GetCurrentUserId(),
            GetCurrentUserRole(),
            cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RetakeRequestResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var request = await _service.GetByIdAsync(
            id,
            GetCurrentUserId(),
            GetCurrentUserRole(),
            cancellationToken);
        return request is null
            ? NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена"
            })
            : Ok(request);
    }

    [HttpPost]
    [Authorize(Roles = "Student")]
    public async Task<ActionResult<RetakeRequestResponse>> Create(
        CreateRetakeRequestRequest input,
        CancellationToken cancellationToken)
    {
        var (result, created) = await _service.CreateAsync(
            input, GetCurrentUserId(), cancellationToken);
        if (result == RequestChangeResult.InvalidReference)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Указана несуществующая дисциплина или не найден текущий пользователь"
            });
        }

        return CreatedAtAction(nameof(GetById), new { id = created!.Id }, created);
    }

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = "HeadOfDepartment")]
    public async Task<IActionResult> Assign(
        int id,
        AssignRetakeRequestRequest input,
        CancellationToken cancellationToken)
    {
        var result = await _service.AssignAsync(
            id, input.AssigneeUserId, cancellationToken);
        return ToActionResult(result);
    }

    [HttpPatch("{id:int}/claim")]
    [Authorize(Roles = "Teacher")]
    public async Task<IActionResult> Claim(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.ClaimAsync(
            id,
            GetCurrentUserId(),
            cancellationToken);
        return ToActionResult(result);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Student,Teacher")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        ChangeRetakeRequestStatusRequest input,
        CancellationToken cancellationToken)
    {
        var result = await _service.ChangeStatusAsync(
            id,
            input.Status,
            GetCurrentUserId(),
            input.RetakeDate,
            input.RetakeTime,
            input.Audience,
            cancellationToken);
        return ToActionResult(result);
    }

    [HttpPatch("{id:int}/reset-assignment")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ResetAssignment(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.ResetAssignmentAsync(id, cancellationToken);
        return ToActionResult(result);
    }

    private IActionResult ToActionResult(
        (RequestChangeResult Result, RetakeRequestResponse? Request) result) =>
        result.Result switch
        {
            RequestChangeResult.Success => Ok(result.Request),
            RequestChangeResult.NotFound => NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "Заявка не найдена"
            }),
            RequestChangeResult.Forbidden => Forbid(),
            RequestChangeResult.Conflict => Conflict(new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Действие противоречит текущему состоянию заявки"
            }),
            RequestChangeResult.InvalidReference => BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Указан несуществующий пользователь"
            }),
            _ => throw new InvalidOperationException("Неизвестный результат изменения заявки")
        };

    private int GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(userId, out var parsedUserId)
            ? parsedUserId
            : throw new InvalidOperationException("В cookie отсутствует корректный идентификатор пользователя");
    }

    private string GetCurrentUserRole() =>
        User.FindFirstValue(ClaimTypes.Role)
        ?? throw new InvalidOperationException("В cookie отсутствует роль пользователя");
}
