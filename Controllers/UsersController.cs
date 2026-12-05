using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController(UserService userService) : ControllerBase
{
    private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "System";
    private string CurrentUserRole => User.FindFirstValue(ClaimTypes.Role) ?? "";

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string search = "",
        [FromQuery] string role = "",
        [FromQuery] string status = "")
    {
        if (CurrentUserRole != "Admin") return Forbid();
        return Ok(await userService.GetUsersAsync(page, pageSize, search, role, status));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        return Ok(await userService.GetUserAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest req)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        var result = await userService.CreateUserAsync(req, CurrentUserName);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest req)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        var result = await userService.UpdateUserAsync(id, req, CurrentUserName);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/toggle-status")]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        return Ok(await userService.ToggleStatusAsync(id));
    }

    [HttpPatch("{id:int}/reset-password")]
    public async Task<IActionResult> ResetPassword(int id, [FromBody] ResetPasswordRequest req)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        return Ok(await userService.ResetPasswordAsync(id, req.NewPassword));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (CurrentUserRole != "Admin") return Forbid();
        return Ok(await userService.DeleteUserAsync(id));
    }
}

