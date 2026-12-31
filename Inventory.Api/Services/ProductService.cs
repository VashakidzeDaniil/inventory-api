using Inventory.Api.Models;

namespace Inventory.Api.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new List<Product>();

        public IReadOnlyList<Product> GetProducts()
        {
            return _products.AsReadOnly();
        }

        public List<Product> GetAll()
        {
            return _products;
        }
        public Product? GetById(int id)
        {
            foreach (var product in _products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }
    }
}