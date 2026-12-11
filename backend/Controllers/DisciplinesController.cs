using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Authorize]
[Route("api/disciplines")]
public sealed class DisciplinesController(IDisciplineService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DisciplineResponse>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));
}
