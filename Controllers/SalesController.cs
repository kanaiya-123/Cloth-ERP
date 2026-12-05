using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize]
public class SalesController(SaleService saleService) : ControllerBase
{
    private string CurrentUserName => User.FindFirstValue(ClaimTypes.Name) ?? "System";

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string search = "", [FromQuery] string status = "")
        => Ok(await saleService.GetSalesAsync(page, pageSize, search, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await saleService.GetSaleAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleRequest req)
    {
        var result = await saleService.CreateSaleAsync(req, CurrentUserName);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPatch("{id:int}/cancel")]
    public async Task<IActionResult> Cancel(int id) => Ok(await saleService.CancelSaleAsync(id));
}

