using System;
using System.Collections.Generic;
using System.Text;
using TarimETicaret.Entity;

namespace TarimETicaret.Business.Abstract
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllProductAsync();
        Task<IEnumerable<Product>> GetActiveProductAsync();
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> SearchProductAsync(string keyword);
        Task<Product?> GetProductByIdAsync(int id);
        Task AddProductAsync(Product product);
        Task UpdateProductAsync(Product product);
        Task DeleteProductAsync(int id);
        Task<bool> IsInStockAsync(int productId, int quantity);
    }
}
