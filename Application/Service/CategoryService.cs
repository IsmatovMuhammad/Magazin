using System.Net;
using Application.DTOs.Category;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Models;

namespace Application.Service;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    private ICategoryRepository repository = categoryRepository;

    public async Task<ApiResponse<bool>> AddCategory(CategoryCreateDto category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            return new ApiResponse<bool>(HttpStatusCode.BadRequest, "Category name is required!", false);

        var categ = new Category { Name = category.Name.Trim() };
        var res = await repository.AddCategory(categ);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Category added !", true)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Category not added !", false);
    }

    public async Task<ApiResponse<bool>> DeleteCategory(int id)
    {
        var res = await repository.DeleteCategory(id);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted !", true)
            : new ApiResponse<bool>(HttpStatusCode.NotFound, "Category not found !", false);
    }

    public async Task<ApiResponse<int>> GetAmountOfCategories(CategoryFilter? categoryFilter)
    {
        categoryFilter ??= new CategoryFilter();
        var res = await repository.GetAmountOfCategories(categoryFilter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount category", res);
    }

    public async Task<PagedResult<List<CategoryResponseDto>>> GetCategories(CategoryFilter? categoryFilter)
    {
        categoryFilter ??= new CategoryFilter();
        categoryFilter.Page = Math.Max(1, categoryFilter.Page);
        categoryFilter.PageSize = Math.Clamp(categoryFilter.PageSize, 1, 100);

        var (categories, totalRecords) = await repository.GetCategories(categoryFilter);
        var result = categories.Select(x => new CategoryResponseDto
        {
            Id = x.Id,
            Name = x.Name
        }).ToList();

        return new PagedResult<List<CategoryResponseDto>>
        {
            Data = result,
            Page = categoryFilter.Page,
            PageSize = categoryFilter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)categoryFilter.PageSize)
        };
    }

    public async Task<ApiResponse<CategoryResponseDto>> GetCategory(CategoryFilter? categoryFilter, int id)
    {
        categoryFilter ??= new CategoryFilter();
        var conn = await repository.GetCategory(categoryFilter, id);
        if (conn == null)
            return new ApiResponse<CategoryResponseDto>(HttpStatusCode.NotFound, "Category not found!");

        var category = new CategoryResponseDto { Id = conn.Id, Name = conn.Name };
        return new ApiResponse<CategoryResponseDto>(HttpStatusCode.OK, "Category by id.", category);
    }

    public async Task<ApiResponse<bool>> UpdateCategory(int id, CategoryUpdateDto category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
            return new ApiResponse<bool>(HttpStatusCode.BadRequest, "Category name is required!", false);

        var cate = new Category { Id = id, Name = category.Name.Trim() };
        var res = await repository.UpdateCategory(cate);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Category updated !", true)
            : new ApiResponse<bool>(HttpStatusCode.NotFound, "Category not found !", false);
    }
}
