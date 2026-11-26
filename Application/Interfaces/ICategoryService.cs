using Application.DTOs.Category;
using Application.Responses;
using Domain.Filters;
using Domain.Models;
using Infrastructure.Repository;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category);
    Task<ApiResponse<bool>> DeleteCategory(int id);
    Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category);
    Task<ApiResponse<CategoryResponseDto>> GetCategory(CategoryFilter? categoryFilter, int id);
    Task<ApiResponse<List<CategoryResponseDto>>> GetCategories(CategoryFilter? categoryFilter);
    Task<ApiResponse<int>> GetAmountOfCategories(CategoryFilter? categoryFilter);
}
