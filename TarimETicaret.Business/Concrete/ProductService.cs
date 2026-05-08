using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Business.Abstract;
using TarimETicaret.Data.Abstract;
using TarimETicaret.Entity;

namespace TarimETicaret.Business.Concrete
{
    public class ProductService : IProductService
    {
        private readonly IGenericRepository<Product> _productRepository;

        public ProductService(IGenericRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }
        public async Task AddProductAsync(Product product)
        {
            product.CreatedAt = DateTime.Now;
            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            if(product != null)
            {
                product.IsActive = false;
                product.UpdatedAt = DateTime.Now;
                _productRepository.Update(product);
                await _productRepository.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Product>> GetActiveProductAsync()
        {
            return await _productRepository.GetAllAsync(p => p.IsActive);
        }

        public async Task<IEnumerable<Product>> GetAllProductAsync()
        {
            return await _productRepository.GetAllAsync();
        }

        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _productRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _productRepository.GetAllAsync(p => p.IsActive && p.CategoryId == categoryId);
        }

        public async Task<bool> IsInStockAsync(int productId, int quantity)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            return product != null && product.IsActive && product.StockQuantity >= quantity;
        }

        public async Task<IEnumerable<Product>> SearchProductAsync(string keyword)
        {
            return await _productRepository.GetAllAsync(p => p.IsActive && p.Name.Contains(keyword));
        }

        public async Task UpdateProductAsync(Product product)
        {
            product.UpdatedAt = DateTime.Now;
            _productRepository.Update(product);
            await _productRepository.SaveChangesAsync();
        }
    }
}
