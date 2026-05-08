using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminCategoryController : Controller
    {
        private readonly ICategoryService _categoryService;

        public AdminCategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        public async Task<IActionResult> Create()
        {
            await LoadParentCategories();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category)
        {
            if (!ModelState.IsValid)
            {
                await LoadParentCategories(0);
                return View(category);
            }

            await _categoryService.AddCategoryAsync(category);
            TempData["Success"] = "Kategori Başarıyla Eklendi";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            var category = await _categoryService.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound();
            await LoadParentCategories(id);
            return View(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Category category)
        {
            if(!ModelState.IsValid){
                await LoadParentCategories(category.Id);
                return View(category);
            }

            await _categoryService.UpdateCategoryAsync(category);
            TempData["Success"] = "Kategori Başarıyla Güncellendi";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryService.DeleteCategoryAsync(id);
            TempData["Success"] = "Kategori Başarıyla Silindi";
            return RedirectToAction("Index");
        }
        private async Task LoadParentCategories(int? excludeId = null)
        {
            var categories = await _categoryService.GetMainCategoriesAsync();

            if (excludeId.HasValue)
            {
                categories = categories.Where(c => c.Id != excludeId.Value);
            }
            ViewBag.ParentCategories = new SelectList(categories, "Id", "Name");
        }
    }
}
