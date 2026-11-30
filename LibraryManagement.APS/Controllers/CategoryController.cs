using AutoMapper;
using LibraryManagement.APS.DTOs;
using LibraryManagement.Business.Interfaces;
using LibraryManagement.Business.Services;
using LibraryManagement.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.APS.Controllers
{
  
    public class CategoryController : BaseController
    {
        private readonly ICategoryService _categoryService;
        private readonly IBookService _bookService;
        private readonly IMapper _mapper;

        public CategoryController(ICategoryService categoryService, IBookService bookService, IMapper mapper)
        {
            _categoryService = categoryService;
            _bookService = bookService;
            _mapper = mapper;
        }

        [HttpPost]
        public async Task<IActionResult> AddCategory(CategoryDto categoryDto)
        {
            // Convert CategoryDto (Request) into Category Entity.
            var category = _mapper.Map<CategoryDto, Category>(categoryDto);

            await _categoryService.AddCategoryAsync(category);

            // Convert Category Entity into CategoryDto (Response).
            var result = _mapper.Map<Category, CategoryDto>(category);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, CategoryDto categoryDto)
        {
            await _categoryService.UpdateCategoryAsync(id, categoryDto.Name, categoryDto.Description);
            var category = await _categoryService.GetByIdAsync(id);
            // Check if the Category exists.
            if (category == null)
            {
                return NotFound();
            }
            // Convert Category Entity into CategoryDto.
            var result = _mapper.Map<Category, CategoryDto>(category);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            await _categoryService.DeleteCategoryAsync(id);
            return NoContent();
        }

        // GET: api/Category
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _categoryService.GetAllAsync();

            // Map the Category into CategoryDto.
            var mappedCategories = _mapper.Map<IEnumerable<CategoryDto>>(categories);

            return Ok(mappedCategories);
        }

        // GET: api/Category/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryWithBooks(int id)
        {
            var category = await _categoryService.GetCategoryWithBooksAsync(id);

            // Check if the Category exists.
            if (category == null)
            {
                return NotFound();
            }
            // Map the Category  into CategoryDto.
            var mappedCategory = _mapper.Map<Category, CategoryDto>(category);

            return Ok(mappedCategory);
        }
    }
}
