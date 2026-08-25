using LeaveMgmt.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LeaveMgmt.Api.Controllers;

[ApiController]
[Route("api/leave-types")]
[Authorize]
public class LeaveTypesController : ControllerBase
{
    private readonly ILeaveTypeRepository _leaveTypes;
    public LeaveTypesController(ILeaveTypeRepository leaveTypes) => _leaveTypes = leaveTypes;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _leaveTypes.GetAllActiveAsync());
}
