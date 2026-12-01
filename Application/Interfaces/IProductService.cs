using Application.DTOs.Product;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<bool>> AddProductAsync(ProductCreateDto product);
    Task<ApiResponse<bool>> DeleteProductAsync(int id);
    Task<ApiResponse<bool>> UpdateProductAsync(int id, ProductUpdateDto product);
    Task<ApiResponse<ProductResponseDto>> GetProductAsync(ProductFilter? productFilter, int id);
    Task<ApiResponse<List<ProductResponseDto>>> GetProducts(ProductFilter? productFilter);
    Task<ApiResponse<List<ProductResponseDto>>> GetProductByCategory(ProductFilter? productFilter, string name);
    Task<ApiResponse<decimal>> GetAmountOfProducts(ProductFilter? productFilter);
    Task<ApiResponse<decimal>> GetAmountOfPtoductsByCategory(ProductFilter? productFilter, string name);
    Task<ApiResponse<decimal>> GetMinPriceOfProductByCategory(ProductFilter? productFilter, string name);
    Task<ApiResponse<decimal>> GetMaxPriceOfProductByCategory(ProductFilter? productFilter, string name);
    Task<ApiResponse<decimal>> GetAveragePriceOfProductbyCategory(ProductFilter? productFilter, string name);
    Task<ApiResponse<decimal>> GetTotalPriceOfProducts(ProductFilter? productFilter);
}
