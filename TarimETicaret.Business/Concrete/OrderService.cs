using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Data.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.Business.Concrete
{
    public class OrderService : IOrderService
    {
        private readonly IGenericRepository<Order> _orderRepository;
        private readonly IGenericRepository<OrderItem> _orderItemRepository;
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IGenericRepository<Product> _productRepository;

        public OrderService(
            IGenericRepository<Order> orderRepository,
            IGenericRepository<OrderItem> orderItemRepository,
            IGenericRepository<Cart> cartRepository,
            IGenericRepository<CartItem> cartItemRepository,
            IGenericRepository<Product> productRepository
            )
        {
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
        }

        public async Task CancelOrderAsync(int orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order != null)
            {
                var orderItems = await _orderItemRepository.GetAllAsync(oi => oi.OrderId == orderId);
                foreach (var item in orderItems)
                {
                    var product = await _productRepository.GetByIdAsync(item.ProductId);
                    if (product != null)
                    {
                        product.StockQuantity += item.Quantity;
                        _productRepository.Update(product);
                    }
                }
                order.OrderStatus = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.Now;
                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();
            }
        }

        public async Task<Order> CreateOrderAsync(string userId, string addressDetail)
        {
            var cart = await _cartRepository.GetQueryable()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null)
                throw new Exception("Sepet Bulunamadı");


            if (!cart.CartItems.Any())
                throw new Exception("Sepet Boş");

            var order = new Order
            {
                UserId = userId,
                OrderDate = DateTime.Now,
                AddressDetail = addressDetail,
                OrderStatus = OrderStatus.Pending,
                PaymentStatus = PaymentStatus.Pending,
                CreatedAt = DateTime.Now
            };

            decimal totalAmount = 0;

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            foreach (var cartItem in cart.CartItems)
            {
                var product = await _productRepository.GetByIdAsync(cartItem.ProductId);
                if (product == null || !product.IsActive)
                    throw new Exception($"Ürün pasif ya da mevcut değil: {cartItem.ProductId}");

                if (product.StockQuantity < cartItem.Quantity)
                    throw new Exception($"Yetersiz stok: {product.Name}");

                var orderItem = new OrderItem
                {
                    OrderId = order.Id,
                    ProductId = product.Id,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price,
                    CreatedAt = DateTime.Now
                };

                totalAmount += product.Price * cartItem.Quantity;

                product.StockQuantity -= cartItem.Quantity;
                _productRepository.Update(product);

                await _orderItemRepository.AddAsync(orderItem);
            }
            order.TotalAmount = totalAmount;
            _orderRepository.Update(order);

            foreach (var cartItem in cart.CartItems)
            {
                _cartItemRepository.Delete(cartItem);
            }

            await _orderRepository.SaveChangesAsync();

            return order;
        }

        public async Task<IEnumerable<Order>> GetAllOrderAsync()
        {
            // Admin tarafı için: tüm siparişler + kalemleri + ürünleri + kullanıcı bilgisi
            return await _orderRepository.GetQueryable()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderByIdAsync(int id)
        {
            // Detay sayfası için: kalemler + ürünleri + ödeme + kullanıcı
            return await _orderRepository.GetQueryable()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<IEnumerable<Order>> GetOrderByUserIdAsync(string userId)
        {
            // Siparişlerim sayfası için: kalem sayısı/toplamı görünsün
            return await _orderRepository.GetQueryable()
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order != null)
            {
                order.OrderStatus = status;
                order.UpdatedAt = DateTime.Now;
                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();
            }
        }

        public async Task UpdatePaymentStatusAsync(int orderId, PaymentStatus status)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order != null)
            {
                order.PaymentStatus = status;
                order.UpdatedAt = DateTime.Now;
                _orderRepository.Update(order);
                await _orderRepository.SaveChangesAsync();
            }
        }
    }
}