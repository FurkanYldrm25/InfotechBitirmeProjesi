using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Data.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.Business.Concrete
{
    public class CartService : ICartService
    {
        private readonly IGenericRepository<Cart> _cartRepository;
        private readonly IGenericRepository<CartItem> _cartItemRepository;
        private readonly IGenericRepository<Product> _productRepository;

        public CartService(
         IGenericRepository<Cart> cartRepository,
         IGenericRepository<CartItem> cartItemRepository,
         IGenericRepository<Product> productRepository)
        {
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _productRepository = productRepository;
        }
        public async Task AddToCartAsync(string userId, int productId, int quantity)
        {
            var cart = await GetCartByUserIdAsync(userId);

            if(cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CreatedAt = DateTime.Now
                };
                await _cartRepository.AddAsync(cart);
                await _cartRepository.SaveChangesAsync();
            }

            var cartItems = await _cartItemRepository.GetAllAsync(ci => ci.CartId == cart.Id && ci.ProductId == productId);
            var existingItem = cartItems.FirstOrDefault();

            if(existingItem != null)
            {
                existingItem.Quantity += quantity;
                _cartItemRepository.Update(existingItem);
            }
            else
            {
                var newItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity,
                    CreatedAt = DateTime.Now
                };
                await _cartItemRepository.AddAsync(newItem);
            }
            await _cartItemRepository.SaveChangesAsync();
        }

        public async Task ClearCartAsync(string userId)
        { // Sipariş tamamlandıktan sonra tüm sepeti temizlemek için yazılmıştır.
            var cart = await GetCartByUserIdAsync(userId);
            if (cart != null)
            {
                var cartItems = await _cartItemRepository.GetAllAsync(ci => ci.CartId == cart.Id);
                foreach (var item in cartItems)
                {
                    _cartItemRepository.Delete(item);
                }
                await _cartItemRepository.SaveChangesAsync();
            }
        }

        public async Task<Cart?> GetCartByUserIdAsync(string userId)
        {
            return await _cartRepository.GetQueryable()
                .Include(c => c.CartItems)
                    .ThenInclude(ci => ci.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);



            //İlk yazılan bu kod parçasında şöyle bir sorun meydana gelmiştir:
            //GetCartByUserIdAsync metodu, Cart nesnesini döndürürken CartItems navigation property'sini Include etmiyordu. Bu yüzden AddToCartAsync metodunda sepette aynı ürünün olup olmadığı kontrol edilemiyordu. Sonuç olarak miktar güncellemesi yapılamıyor, her ekleme yeni bir CartItem oluşturuyordu.
            //Include eklenerek bu sorun giderilmiştir.

            /*var carts = await _cartRepository.GetAllAsync(c => c.UserId == userId);
            return carts.FirstOrDefault();*/
        }

        public async Task<int> GetCartItemCountAsync(string userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            if (cart == null) return 0;
            
                var cartItems = await _cartItemRepository.GetAllAsync(ci => ci.CartId == cart.Id);
                return cartItems.Sum(ci => ci.Quantity);
        }

        public async Task<decimal> GetCartTotalAsync(string userId)
        {
            var cart = await GetCartByUserIdAsync(userId);
            if (cart == null) return 0;

            var cartItems = await _cartItemRepository.GetAllAsync(ci => ci.CartId == cart.Id);
            decimal total = 0;

            foreach (var item in cartItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if(product != null)
                {
                    total += product.Price * item.Quantity;
                }
            }
            return total;
        }

        public async Task RemoveFromCartAsync(int cartItemId)
        {
            var cartItem = await _cartItemRepository.GetByIdAsync(cartItemId);
            if(cartItem != null)
            {
                _cartItemRepository.Delete(cartItem);
                await _cartItemRepository.SaveChangesAsync();
            }
        }

        public async Task UpdateQuantityAsync(int cartItemId, int quantity)
        {
            var cartItem = await _cartItemRepository.GetByIdAsync(cartItemId);
            if(cartItem != null)
            {
                cartItem.Quantity = quantity;
                _cartItemRepository.Update(cartItem);
                await _cartItemRepository.SaveChangesAsync();
            }
        }
    }
}
