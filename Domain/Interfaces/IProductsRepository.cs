using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IProductsRepository
{
    Task<bool> AddProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> UpdateProductAsync(Product product);
    Task<Product?> GetProductAsync(ProductFilter productFilter, int id);
    Task<(List<Product> products, int TotalRecords)> GetProducts(ProductFilter productFilter);
    Task<(List<Product> products, int TotalRecords)> GetProductByCategory(ProductFilter productFilter, string name);
    Task<decimal> GetAmountOfProducts(ProductFilter productFilter);
    Task<decimal> GetAmountOfPtoductsByCategory(ProductFilter productFilter, string name);
    Task<decimal> GetMinPriceOfProductByCategory(ProductFilter productFilter, string name);
    Task<decimal> GetMaxPriceOfProductByCategory(ProductFilter productFilter, string name);
    Task<decimal> GetAveragePriceOfProductbyCategory(ProductFilter productFilter, string name);
    Task<decimal> GetTotalPriceOfProducts(ProductFilter productFilter);
}
