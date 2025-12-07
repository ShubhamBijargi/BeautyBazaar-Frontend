using BeautyBazaar.Data;
using BeautyBazaar.Models;
using BeautyBazaar.Repositories;
using Microsoft.EntityFrameworkCore;

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CategoryRepository> _logger;

    public CategoryRepository(ApplicationDbContext context, ILogger<CategoryRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    // ---------------- CREATE ----------------
    public async Task<int> CreateCategoryAsync(Category objCat)
    {
        try
        {
            await _context.Categories.AddAsync(objCat);
            return await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateCategoryAsync");
            return 0;
        }
    }

    // ---------------- GET ALL ----------------
    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        try
        {
            return await _context.Categories
                .AsNoTracking()
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllCategoriesAsync");
            return new List<Category>();
        }
    }

    // ---------------- GET BY ID ----------------
    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        try
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetCategoryByIdAsync");
            return null;
        }
    }

    // ---------------- UPDATE ----------------
    public async Task<int> UpdateCategoryAsync(int id, Category objCat)
    {
        try
        {
            var existing = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (existing == null)
                return 0;

            // Update only allowed fields
            existing.Name = objCat.Name;
            existing.Description = objCat.Description;
            existing.UpdatedAt = DateTime.UtcNow;

            return await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateCategoryAsync");
            return 0;
        }
    }

    // ---------------- DELETE ----------------
    public async Task<int> DeleteCategoryAsync(int id)
    {
        try
        {
            var objCat = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (objCat == null)
                return 0;

            _context.Categories.Remove(objCat);
            return await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteCategoryAsync");
            return 0;
        }
    }
}