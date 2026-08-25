using LeaveMgmt.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize(Roles = "Manager")]
public class DashboardController : ControllerBase
{
    private readonly ILeaveRequestService _service;
    public DashboardController(ILeaveRequestService service) => _service = service;

    [HttpGet("stats")]
    public async Task<IActionResult> Stats() => Ok(await _service.GetStatsAsync());
}
