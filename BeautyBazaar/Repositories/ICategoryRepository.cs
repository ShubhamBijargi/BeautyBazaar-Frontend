using BeautyBazaar.DTO.Category;
using BeautyBazaar.Models;

namespace BeautyBazaar.Repositories;

public interface ICategoryRepository
{
    Task<int> CreateCategoryAsync(Category objCat);
    Task<List<Category>> GetAllCategoriesAsync();
    Task<Category?> GetCategoryByIdAsync(int id);
    Task<int> UpdateCategoryAsync(int id, Category objCat);
    Task<int> DeleteCategoryAsync(int id);
}
