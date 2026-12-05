using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClothERP.DTOs;
using ClothERP.Services;

namespace ClothERP.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController(ProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1, [FromQuery] int pageSize = 10,
        [FromQuery] string search = "", [FromQuery] string category = "", [FromQuery] string status = "")
        => Ok(await productService.GetProductsAsync(page, pageSize, search, category, status));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) => Ok(await productService.GetProductAsync(id));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest req)
    {
        var result = await productService.CreateProductAsync(req);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] CreateProductRequest req)
    {
        var result = await productService.UpdateProductAsync(id, req);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) => Ok(await productService.DeleteProductAsync(id));
}

