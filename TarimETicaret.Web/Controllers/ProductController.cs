using Microsoft.AspNetCore.Mvc;
using System.Reflection.Metadata.Ecma335;
using TarimETicaret.Business.Abstract;

namespace TarimETicaret.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(int? categoryId, string? search, string? sortBy)
        {
            //Filtreleme işlemi parametrelerde de görüldüğü üzere üç bileşen ile yapılacaktır. Örneğin: /Product?categoryId=3&search=pulluk&sortBy=price_asc
            var products = categoryId.HasValue
                ? await _productService.GetProductsByCategoryAsync(categoryId.Value)
                : await _productService.GetActiveProductAsync();

            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase));
            }

            switch (sortBy)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                case "name_asc":
                    products = products.OrderBy(p => p.Name);
                    break;
                case "newest":
                    products = products.OrderByDescending(p => p.CreatedAt);
                    break;
                default:
                    products = products.OrderByDescending(p => p.CreatedAt);
                    break;
            }

            var categories = await _categoryService.GetActiveCategoriesAsync();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategory = categoryId;
            ViewBag.SearchTerm = search;
            ViewBag.SortBy = sortBy;

            return View(products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);

            if (product == null || !product.IsActive)
                return NotFound();

            var relatedProducts = await _productService.GetProductsByCategoryAsync(product.CategoryId);
            ViewBag.RelatedProducts = relatedProducts.Where(p => p.Id != id).Take(4);
            //Ürün detay sayfasında aynı kategoriden kendisi hariç azami 4 ürünü daha "Benzer Ürünler" olarak gösterir.

            return View(product);
        }
    }
}
