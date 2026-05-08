using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Entity;
using TarimETicaret.Entity.DTOs;

namespace TarimETicaret.Web.Controllers
{
    [Authorize]
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly ICartService _cartService;
        private readonly IPaymentService _paymentService;

        public OrderController(IOrderService orderService, ICartService cartService, IPaymentService paymentService)
        {
            _orderService = orderService;
            _cartService = cartService;
            _paymentService = paymentService;
        }

        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }

        public async Task<IActionResult> Checkout()
        {
            var cart = await _cartService.GetCartByUserIdAsync(GetUserId());
            if(cart == null || !cart.CartItems.Any())
            {
                TempData["Error"] = "Sepetiniz Boş";
                return RedirectToAction("Index", "Cart");
            }

            ViewBag.CartTotal = await _cartService.GetCartTotalAsync(GetUserId());
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlaceOrder(string addressDetail, PaymentRequest paymentRequest)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(GetUserId(), addressDetail);

                paymentRequest.OrderId = order.Id;
                paymentRequest.Amount = order.TotalAmount;

                var paymentResult = await _paymentService.ProcessPaymentAsync(paymentRequest);

                if (paymentResult.IsSuccessful)
                {
                    await _orderService.UpdatePaymentStatusAsync(order.Id, PaymentStatus.Paid);
                    await _orderService.UpdateOrderStatusAsync(order.Id, OrderStatus.Confirmed);
                    TempData["Success"] = "Siparişiniz başarıyla oluşturuldu";
                    return RedirectToAction("OrderDetail", new { id = order.Id });
                }
                else
                {
                    await _orderService.CancelOrderAsync(order.Id);
                    TempData["Error"] = "Ödeme Başarısız: " + paymentResult.ErrorMessage;
                    return RedirectToAction("Checkout");
                }
            }
            catch(Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Checkout");
            }
        }
        public async Task<IActionResult> MyOrders()
        {
            var orders = await _orderService.GetOrderByUserIdAsync(GetUserId());
            return View(orders.OrderByDescending(o => o.OrderDate));
        }

        public async Task<IActionResult> OrderDetail(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null || order.UserId != GetUserId())
                return NotFound();

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null || order.UserId != GetUserId())
                return NotFound();

            if(order.OrderStatus != OrderStatus.Pending && order.OrderStatus != OrderStatus.Confirmed)
            {
                TempData["Error"] = "Bu Sipariş İptal Edilemez. Lütfen İade Süreçlerini Takip Edin";
                return RedirectToAction("OrderDetail", new { id });
            }

            await _orderService.CancelOrderAsync(id);
            TempData["Success"] = "Siparişiniz İptal Edildi";
            return RedirectToAction("MyOrders");
        }
    }
}
