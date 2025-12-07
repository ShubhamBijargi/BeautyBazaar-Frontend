using BeautyBazaar.Models;
using BeautyBazaar.Repositories;

namespace BeautyBazaar.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(ICategoryRepository categoryRepository, ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<int> CreateCategoryAsync(Category objCat)
    {
        try
        {
            return await _categoryRepository.CreateCategoryAsync(objCat);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in CreateCategoryAsync");
            return 0;
        }
    }

    public async Task<List<Category>> GetAllCategoriesAsync()
    {
        try
        {
            return await _categoryRepository.GetAllCategoriesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetAllCategoriesAsync");
            return new List<Category>();
        }
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        try
        {
            return await _categoryRepository.GetCategoryByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetCategoryByIdAsync");
            return null;
        }
    }

    public async Task<int> UpdateCategoryAsync(int id, Category objCat)
    {
        try
        {
            return await _categoryRepository.UpdateCategoryAsync(id, objCat);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in UpdateCategoryAsync");
            return 0;
        }
    }

    public async Task<int> DeleteCategoryAsync(int id)
    {
        try
        {
            return await _categoryRepository.DeleteCategoryAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in DeleteCategoryAsync");
            return 0;
        }
    }
}
