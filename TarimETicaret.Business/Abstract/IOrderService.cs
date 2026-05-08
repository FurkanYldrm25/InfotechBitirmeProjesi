using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Entity;

namespace TarimETicaret.Business.Abstract
{
    public interface IOrderService
    {
        Task<Order?> GetOrderByIdAsync(int id);
        Task<IEnumerable<Order>> GetOrderByUserIdAsync(string userId);
        Task<IEnumerable<Order>> GetAllOrderAsync();
        Task<Order> CreateOrderAsync(string userId, string addressDetail);
        Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
        Task UpdatePaymentStatusAsync(int orderId, PaymentStatus status);
        Task CancelOrderAsync(int orderId);
    }
}
