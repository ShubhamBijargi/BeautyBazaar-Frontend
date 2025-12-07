using AutoMapper;
using BeautyBazaar.DTO.Category;
using BeautyBazaar.Models;
using BeautyBazaar.Services;
using Microsoft.AspNetCore.Mvc;

namespace BeautyBazaar.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoryController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    // -----------------------------------------------------------
    // CREATE CATEGORY
    // -----------------------------------------------------------
    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
    {
        var category = _mapper.Map<Category>(dto);
        category.CreatedAt = DateTime.UtcNow;

        var result = await _categoryService.CreateCategoryAsync(category);

        if (result == 0)
            return BadRequest(new { message = "Failed to create category." });

        return Ok(new { message = "Category created successfully." });
    }

    // -----------------------------------------------------------
    // GET ALL CATEGORIES
    // -----------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();
        var response = _mapper.Map<List<CategoryResponseDto>>(categories);

        return Ok(response);
    }

    // -----------------------------------------------------------
    // GET CATEGORY BY ID
    // -----------------------------------------------------------
    [HttpGet("{id}")]
    public async Task<IActionResult> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        var response = _mapper.Map<CategoryResponseDto>(category);
        return Ok(response);
    }

    // -----------------------------------------------------------
    // UPDATE CATEGORY
    // -----------------------------------------------------------
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCategory(int id, [FromBody] UpdateCategoryDto dto)
    {
        var existingCategory = await _categoryService.GetCategoryByIdAsync(id);

        if (existingCategory == null)
            return NotFound(new { message = "Category not found." });

        // Map updated fields
        _mapper.Map(dto, existingCategory);
        existingCategory.UpdatedAt = DateTime.UtcNow;

        var result = await _categoryService.UpdateCategoryAsync(id, existingCategory);

        if (result == 0)
            return BadRequest(new { message = "Failed to update category." });

        return Ok(new { message = "Category updated successfully." });
    }

    // -----------------------------------------------------------
    // DELETE CATEGORY
    // -----------------------------------------------------------
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
            return NotFound(new { message = "Category not found." });

        var result = await _categoryService.DeleteCategoryAsync(id);

        if (result == 0)
            return BadRequest(new { message = "Failed to delete category." });

        return Ok(new { message = "Category deleted successfully." });
    }
}