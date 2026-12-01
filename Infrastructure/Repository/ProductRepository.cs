using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repository;

public class ProductRepository(DataBase dataBase) : IProductsRepository
{
    private DataBase data = dataBase;

    private IQueryable<Product> FilterProducts(ProductFilter productFilter)
    {
        IQueryable<Product> products = data.Products.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(productFilter.Name))
        {
            var name = productFilter.Name.Trim().ToLower();
            products = products.Where(x => x.Name.ToLower().Contains(name));
        }
        if (productFilter.Price.HasValue)
            products = products.Where(x => x.Price == productFilter.Price.Value);
        if (productFilter.CategoryId.HasValue)
            products = products.Where(x => x.CategoryId == productFilter.CategoryId.Value);

        return products;
    }

    public async Task<bool> AddProductAsync(Product product)
    {
        data.Products.Add(product);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var del = await data.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (del == null) return false;

        data.Products.Remove(del);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<decimal> GetAmountOfProducts(ProductFilter productFilter)
    {
        return await FilterProducts(productFilter).SumAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetAmountOfPtoductsByCategory(ProductFilter productFilter, string name)
    {
        return await FilterProducts(productFilter)
            .Where(x => x.Category != null && x.Category.Name.ToLower() == name.Trim().ToLower())
            .SumAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetAveragePriceOfProductbyCategory(ProductFilter productFilter, string name)
    {
        return await FilterProducts(productFilter)
            .Where(x => x.Category != null && x.Category.Name.ToLower() == name.Trim().ToLower())
            .AverageAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetMaxPriceOfProductByCategory(ProductFilter productFilter, string name)
    {
        return await FilterProducts(productFilter)
            .Where(x => x.Category != null && x.Category.Name.ToLower() == name.Trim().ToLower())
            .MaxAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetMinPriceOfProductByCategory(ProductFilter productFilter, string name)
    {
        return await FilterProducts(productFilter)
            .Where(x => x.Category != null && x.Category.Name.ToLower() == name.Trim().ToLower())
            .MinAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<Product?> GetProductAsync(ProductFilter productFilter, int id)
    {
        return await data.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<(List<Product> products, int TotalRecords)> GetProductByCategory(ProductFilter productFilter, string name)
    {
        var products = FilterProducts(productFilter)
            .Where(x => x.Category != null && x.Category.Name.ToLower() == name.Trim().ToLower());

        var totalRecords = await products.CountAsync();
        var offset = (productFilter.Page - 1) * productFilter.PageSize;
        var pageProduct = await products.OrderBy(x => x.Id)
            .Skip(offset).Take(productFilter.PageSize).ToListAsync();

        return (pageProduct, totalRecords);
    }

    public async Task<(List<Product> products, int TotalRecords)> GetProducts(ProductFilter productFilter)
    {
        var products = FilterProducts(productFilter);
        var totalRecords = await products.CountAsync();
        var offset = (productFilter.Page - 1) * productFilter.PageSize;
        var pageProduct = await products.OrderBy(x => x.Id)
            .Skip(offset).Take(productFilter.PageSize).ToListAsync();

        return (pageProduct, totalRecords);
    }

    public async Task<decimal> GetTotalPriceOfProducts(ProductFilter productFilter)
    {
        return await FilterProducts(productFilter).SumAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<bool> UpdateProductAsync(Product product)
    {
        var upd = await data.Products.FirstOrDefaultAsync(x => x.Id == product.Id);
        if (upd == null) return false;

        upd.Name = product.Name;
        upd.Price = product.Price;
        upd.CategoryId = product.CategoryId;
        var res = await data.SaveChangesAsync();
        return res > 0;
    }
}