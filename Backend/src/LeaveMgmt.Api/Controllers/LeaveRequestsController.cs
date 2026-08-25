using System.Security.Claims;
using LeaveMgmt.Application.DTOs;
using LeaveMgmt.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Api.Controllers;

[ApiController]
[Route("api/leave-requests")]
[Authorize]
public class LeaveRequestsController : ControllerBase
{
    private readonly ILeaveRequestService _service;
    public LeaveRequestsController(ILeaveRequestService service) => _service = service;

    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("mine")]
    public async Task<IActionResult> Mine() => Ok(await _service.GetMineAsync(CurrentUserId));

    [HttpGet("balance")]
    public async Task<IActionResult> Balance() => Ok(await _service.GetBalanceAsync(CurrentUserId));

    [HttpPost]
    public async Task<IActionResult> Create(CreateLeaveRequestDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(CurrentUserId, dto);
            return StatusCode(201, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> All([FromQuery] string? status) => Ok(await _service.GetAllAsync(status));

    [HttpPatch("{id}/decision")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Decide(int id, DecisionDto dto)
    {
        try
        {
            var updated = await _service.DecideAsync(id, CurrentUserId, dto);
            return Ok(updated);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}/logs")]
    public async Task<IActionResult> Logs(int id) => Ok(await _service.GetLogsAsync(id));
}
