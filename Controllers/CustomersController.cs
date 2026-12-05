using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize]
public class CustomersController(CustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string search = "", [FromQuery] string type = "", [FromQuery] string status = "")
        => Ok(await customerService.GetCustomersAsync(page, pageSize, search, type, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await customerService.GetCustomerAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCustomerRequest req)
    {
        var result = await customerService.CreateCustomerAsync(req);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateCustomerRequest req)
    {
        var result = await customerService.UpdateCustomerAsync(id, req);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Ok(await customerService.DeleteCustomerAsync(id));
}

