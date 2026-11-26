using Domain.Filters;
using Domain.Models;

namespace Domain.Interfaces;

public interface IProductsRepository
{
    Task<bool> AddProductAsync(Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<bool> UpdateProductAsync(Product product);
    Task<Product> GetProductAsync(ProductFilter productFilter, int id);
    Task<List<Product>> GetProducts(ProductFilter productFilter);
    Task<List<Product>> GetProductByCategory(ProductFilter productFilter, string name);
    Task<decimal> GetAmountOfProducts(ProductFilter productFilter);
    Task<bool> GetAmountOfPtoductsByCategory(ProductFilter productFilter, string name);
    Task<bool> GetMinPriceOfProductByCategory(ProductFilter productFilter, string name);
    Task<bool> GetMaxPriceOfProductByCategory(ProductFilter productFilter, string name);
    Task<bool> GetAveragePriceOfProductbyCategory(ProductFilter productFilter, string name);
    Task<decimal> GetTotalPriceOfProducts(ProductFilter productFilter);
}
