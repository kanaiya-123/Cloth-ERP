using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/purchases")]
[Authorize]
public class PurchasesController(PurchaseService purchaseService) : ControllerBase
{
    private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "System";

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string search = "", [FromQuery] string status = "")
        => Ok(await purchaseService.GetPurchasesAsync(page, pageSize, search, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await purchaseService.GetPurchaseAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePurchaseRequest req)
    {
        var result = await purchaseService.CreatePurchaseAsync(req, CurrentUserName);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/receive")]
    public async Task<IActionResult> Receive(int id) => Ok(await purchaseService.ReceivePurchaseAsync(id));
}

