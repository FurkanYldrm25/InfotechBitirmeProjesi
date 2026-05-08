using Microsoft.AspNetCore.Mvc;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _categoryService.GetActiveCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("main")]
        public async Task<IActionResult> GetMain()
        {
            var categories = await _categoryService.GetMainCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound(new { message = "Kategori bulunamadı." });
            return Ok(category);
        }

        [HttpGet("{parentId}/subcategories")]
        public async Task<IActionResult> GetSubCategories(int parentId)
        {
            var subCategories = await _categoryService.GetSubCategoriesAsync(parentId);
            return Ok(subCategories);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category category)
        {
            if (category == null)
                return BadRequest(new { message = "Geçersiz kategori verisi." });

            await _categoryService.AddCategoryAsync(category);
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category category)
        {
            if (id != category.Id)
                return BadRequest(new { message = "ID uyuşmuyor." });

            var existing = await _categoryService.GetCategoryByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = "Kategori bulunamadı." });

            await _categoryService.UpdateCategoryAsync(category);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _categoryService.GetCategoryByIdAsync(id);
            if (existing == null)
                return NotFound(new { message = "Kategori bulunamadı." });

            await _categoryService.DeleteCategoryAsync(id);
            return NoContent();
        }
    }
}