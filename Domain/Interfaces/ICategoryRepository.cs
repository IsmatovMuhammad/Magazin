using Domain.Filters;

namespace Domain.Models;

public interface ICategoryRepository
{
    Task<bool> AddCategory(Category category);
    Task<bool> DeleteCategory(int id);
    Task<bool> UpdateCategory(Category category);
    Task<Category> GetCategory(CategoryFilter categoryFilter ,int id);
    Task<(List<Category> Categories, int TotalRecords)> GetCategories(CategoryFilter categoryFilter);
    Task<int> GetAmountOfCategories(CategoryFilter categoryFilter);
}