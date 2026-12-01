using System.Runtime.CompilerServices;
using Application.DTOs.Product;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]

public class ProductController(
    IProductService productService,
    ILogger<ProductController> logger
    ) : Controller
{
    private IProductService service = productService;
    private ILogger<ProductController> _logger = logger;

    [HttpGet]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProducts([FromQuery] ProductFilter? productFilter)
    {
        return await service.GetProducts(productFilter);
    }

    [HttpPost]
    public async Task<ApiResponse<bool>> AddProduct(ProductCreateDto product)
    {
        return await service.AddProductAsync(product);
    }
    
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteProduct(int id)
    {
        return await service.DeleteProductAsync(id);
    }

    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateProduct(int id, ProductUpdateDto product)
    {
        return await service.UpdateProductAsync(id, product);
    }

    [HttpGet("{id:int}")] 
    public async Task<ApiResponse<ProductResponseDto>> GetProduct([FromQuery] ProductFilter? productFilter, int id)
    {
        return await service.GetProductAsync(productFilter, id);
    }

    [HttpGet("name")]
    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductByCategory([FromQuery] ProductFilter? productFilter, string name)
    {
        return await service.GetProductByCategory(productFilter, name);
    }

    [HttpGet("Amount product")]
    public async Task<ApiResponse<decimal>> GetAmountOfProducts([FromQuery] ProductFilter? productFilter)
    {
        return await service.GetAmountOfProducts(productFilter);
    }

    [HttpGet("Amount product by category")]
    public async Task<ApiResponse<bool>> GetAmountOfPtoductsByCategory([FromQuery] ProductFilter? productFilter, string name)
    {
        return await service.GetAmountOfPtoductsByCategory(productFilter, name);
    }

    [HttpGet("Min price product by category")]
    public async Task<ApiResponse<bool>> GetMinPriceOfProductByCategory([FromQuery] ProductFilter? productFilter, string name)
    {
        return await service.GetMinPriceOfProductByCategory(productFilter, name);
    }

    [HttpGet("MaxPrice product category")]
    public async Task<ApiResponse<bool>> GetMaxPriceOfProductByCategory([FromQuery] ProductFilter? productFilter, string name)
    {
        return await service.GetMaxPriceOfProductByCategory(productFilter, name);
    }

    [HttpGet("Average price product by category")]
    public async Task<ApiResponse<bool>> GetAveragePriceOfProductbyCategory([FromQuery] ProductFilter? productFilter, string name)
    {
        return await service.GetAveragePriceOfProductbyCategory(productFilter, name);
    }

    [HttpGet("Total price product")]
    public async Task<ApiResponse<decimal>> GetTotalPriceOfProducts([FromQuery] ProductFilter? productFilter)
    {
        return await service.GetTotalPriceOfProducts(productFilter);
    }
}
