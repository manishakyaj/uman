using CleanArch.FoodApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanArch.FoodApi.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}