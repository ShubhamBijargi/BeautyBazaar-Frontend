using BeautyBazaar.Models;

namespace BeautyBazaar.Services;

public interface ICategoryService
{
    Task<int> CreateCategoryAsync(Category objCat);
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<int> UpdateCategoryAsync(int id, Category objCat);
    Task<int> DeleteCategoryAsync(int id);
}
