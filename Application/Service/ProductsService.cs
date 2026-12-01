using System.Net;
using Application.DTOs.Product;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;

namespace Application.Service;

public class ProductsService(IProductsRepository productsRepository) : IProductService
{
    private IProductsRepository repository = productsRepository;

    private ProductFilter GetFilter(ProductFilter? productFilter)
    {
        productFilter ??= new ProductFilter();
        productFilter.Page = Math.Max(1, productFilter.Page);
        productFilter.PageSize = Math.Clamp(productFilter.PageSize == 0 ? 10 : productFilter.PageSize, 1, 100);
        return productFilter;
    }

    private ProductResponseDto MapProduct(Product product)
    {
        return new ProductResponseDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            CategoryId = product.CategoryId
        };
    }

    public async Task<ApiResponse<bool>> AddProductAsync(ProductCreateDto product)
    {
        if (string.IsNullOrWhiteSpace(product.Name) || product.Price < 0 || product.CategoryId <= 0)
            return new ApiResponse<bool>(HttpStatusCode.BadRequest, "Invalid product data!", false);

        var produc = new Product
        {
            Name = product.Name.Trim(),
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        var res = await repository.AddProductAsync(produc);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Product added !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Product not added !", false);
    }

    public async Task<ApiResponse<bool>> DeleteProductAsync(int id)
    {
        var res = await repository.DeleteProductAsync(id);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", true)
            : new ApiResponse<bool>(HttpStatusCode.NotFound, "Product not found !", false);
    }

    public async Task<ApiResponse<decimal>> GetAmountOfProducts(ProductFilter? productFilter)
    {
        var res = await repository.GetAmountOfProducts(GetFilter(productFilter));
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Amount products ", res);
    }

    public async Task<ApiResponse<decimal>> GetAmountOfPtoductsByCategory(ProductFilter? productFilter, string name)
    {
        var res = await repository.GetAmountOfPtoductsByCategory(GetFilter(productFilter), name);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Total price of products by category", res);
    }

    public async Task<ApiResponse<decimal>> GetAveragePriceOfProductbyCategory(ProductFilter? productFilter, string name)
    {
        var res = await repository.GetAveragePriceOfProductbyCategory(GetFilter(productFilter), name);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Average price product by category", res);
    }

    public async Task<ApiResponse<decimal>> GetMaxPriceOfProductByCategory(ProductFilter? productFilter, string name)
    {
        var res = await repository.GetMaxPriceOfProductByCategory(GetFilter(productFilter), name);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Max price product by category", res);
    }

    public async Task<ApiResponse<decimal>> GetMinPriceOfProductByCategory(ProductFilter? productFilter, string name)
    {
        var res = await repository.GetMinPriceOfProductByCategory(GetFilter(productFilter), name);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Min price product by category", res);
    }

    public async Task<ApiResponse<ProductResponseDto>> GetProductAsync(ProductFilter? productFilter, int id)
    {
        var product = await repository.GetProductAsync(GetFilter(productFilter), id);
        if (product == null)
            return new ApiResponse<ProductResponseDto>(HttpStatusCode.NotFound, "Product not found!");

        return new ApiResponse<ProductResponseDto>(HttpStatusCode.OK, "Product by id.", MapProduct(product));
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProductByCategory(ProductFilter? productFilter, string name)
    {
        var result = await repository.GetProductByCategory(GetFilter(productFilter), name);
        var products = result.products.Select(MapProduct).ToList();
        return new ApiResponse<List<ProductResponseDto>>(HttpStatusCode.OK, "List product by category.", products);
    }

    public async Task<ApiResponse<List<ProductResponseDto>>> GetProducts(ProductFilter? productFilter)
    {
        var result = await repository.GetProducts(GetFilter(productFilter));
        var products = result.products.Select(MapProduct).ToList();
        return new ApiResponse<List<ProductResponseDto>>(HttpStatusCode.OK, "List of Product.", products);
    }

    public async Task<ApiResponse<decimal>> GetTotalPriceOfProducts(ProductFilter? productFilter)
    {
        var res = await repository.GetTotalPriceOfProducts(GetFilter(productFilter));
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Total price products", res);
    }

    public async Task<ApiResponse<bool>> UpdateProductAsync(int id, ProductUpdateDto product)
    {
        if (string.IsNullOrWhiteSpace(product.Name) || product.Price < 0 || product.CategoryId <= 0)
            return new ApiResponse<bool>(HttpStatusCode.BadRequest, "Invalid product data!", false);

        var pr = new Product
        {
            Id = id,
            Name = product.Name.Trim(),
            Price = product.Price,
            CategoryId = product.CategoryId
        };
        var res = await repository.UpdateProductAsync(pr);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Product updated !", true)
            : new ApiResponse<bool>(HttpStatusCode.NotFound, "Product not found !", false);
    }
}
