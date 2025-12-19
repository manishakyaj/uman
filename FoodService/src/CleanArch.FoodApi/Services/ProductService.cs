using CleanArch.FoodApi.Models;
using CleanArch.FoodApi.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CleanArch.FoodApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;
        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public Task AddAsync(Product product) => _repo.AddAsync(product);
        public Task DeleteAsync(int id) => _repo.DeleteAsync(id);
        public Task<IEnumerable<Product>> GetAllAsync() => _repo.GetAllAsync();
        public Task<Product?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);
        public Task UpdateAsync(Product product) => _repo.UpdateAsync(product);
    }
}