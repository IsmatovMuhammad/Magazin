using System.Data.Common;
using System.Xml.Serialization;
using Dapper;
using Domain.Filters;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Infrastructure.Repository;

public class CategoryRepository(DataBase dataBase) : ICategoryRepository
{
    private DataBase data = dataBase;
    public async Task<bool> AddCategory(Category category)
    {
        data.Categories.Add(category);
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteCategory(int id)
    {
        var del = await data.Categories.FirstOrDefaultAsync(x => x.Id == id);
        if(del != null)
        {
            data.Categories.Remove(del);
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

    public async Task<int> GetAmountOfCategories(CategoryFilter categoryFilter)
    {
        return await data.Categories.CountAsync();
    }


    public async Task<(List<Category> Categories, int TotalRecords)> GetCategories(CategoryFilter categoryFilter)
    {
        IQueryable<Category> categories = data.Categories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(categoryFilter.Name))
        {
            var name = categoryFilter.Name.Trim().ToLower();
            categories = categories.Where(x => x.Name.ToLower().Contains(name));
        }

        var totalRecords = await categories.CountAsync();
        var offset  = ((long)categoryFilter.Page - 1) * categoryFilter.PageSize;

        var pageCategory = await categories.OrderBy(x => x.Id).Skip((int)offset)
        .Take(categoryFilter.PageSize).ToListAsync();

        return (pageCategory, totalRecords);
    }

    public async Task<Category?> GetCategory(CategoryFilter categoryFilter, int id)
    {
        return await data.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<bool> UpdateCategory(Category category)
    {
        var upd = await data.Categories.FirstOrDefaultAsync(x => x.Id == category.Id);
        if(upd != null)
        {
            upd.Name = category.Name;
        }
        var res = await data.SaveChangesAsync();
        return res > 0;
    }

}
