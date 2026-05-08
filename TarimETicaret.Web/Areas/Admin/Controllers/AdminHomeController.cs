using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.Web.Areas.Admin.Controllers
{
    //Admin Area'sı yani admin bölmesinde çalışacak
    [Area("Admin")] 
    [Authorize(Roles = "Admin")] //Yetkisi admin olan kullanıcılar erişebilecektir.
    public class AdminHomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ICategoryService _categoryService;

        public AdminHomeController(IProductService productService, IOrderService orderService, ICategoryService categoryService)
        {
            _productService = productService;
            _orderService = orderService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProducts = await _productService.GetAllProductAsync();
            ViewBag.TotalOrders = await _orderService.GetAllOrderAsync();
            ViewBag.TotalCategories = await _categoryService.GetAllCategoriesAsync();

            var orders = await _orderService.GetAllOrderAsync();
            ViewBag.TotalRevenue = orders
                .Where(o => o.PaymentStatus == PaymentStatus.Paid)
                .Sum(o => o.TotalAmount);

            ViewBag.RecentOrders = orders
                .OrderByDescending(o => o.OrderDate)
                .Take(5);

            return View();
        }
    }
}
