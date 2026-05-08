using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TarimETicaret.Business.Abstract;

namespace TarimETicaret.Web.Controllers
{
    [Authorize]
    //Bu sınıf seviyesinde işlem yapabilmek için sisteme kesinlikle giriş yapılmış olmalıdır.
    public class CartController : Controller
    {
        private readonly ICartService _cartService;
        private readonly IProductService _productService;

        public CartController(ICartService cartService, IProductService productService)
        {
            _cartService = cartService;
            _productService = productService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        public async Task<IActionResult> Index()
        {
            var cart = await _cartService.GetCartByUserIdAsync(GetUserId());
            ViewBag.CartTotal = await _cartService.GetCartTotalAsync(GetUserId());
            return View(cart);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var inStock = await _productService.IsInStockAsync(productId, quantity);
            if (!inStock)
            {
                //TempData, Redirect sonrası kaybolan tek seferlik mesajlardan ibarettir. 
                TempData["Error"] = "Yeterli Stok Bulunmamaktadır.";
                return RedirectToAction("Details", "Product", new { id = productId });
            }

            await _cartService.AddToCartAsync(GetUserId(), productId, quantity);
            TempData["Success"] = "Ürün sepete eklendi.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int cartItemId, int quantity)
        {
            if(quantity < 1)
            {
                await _cartService.RemoveFromCartAsync(cartItemId);
            }
            else
            {
                await _cartService.UpdateQuantityAsync(cartItemId, quantity);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromCart(int cartItemId)
        {
            await _cartService.RemoveFromCartAsync(cartItemId);
            TempData["Success"] = "Ürün Sepetten Kaldırıldı.";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ClearCart()
        {
            await _cartService.ClearCartAsync(GetUserId());
            TempData["Success"] = "Sepet Temizlendi";
            return RedirectToAction("Index");
        }
    }
}
