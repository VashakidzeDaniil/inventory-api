using Inventory.Api.Models;

namespace Inventory.Api.Services
{
    public class ProductService
    {
        private readonly List<Product> _products = new () {
                new Product(1, "Milk", 500m, 20),
                new Product(2, "Bread", 250m, 30),
                new Product(3, "Cheese", 1500m, 15)
    };

        public IReadOnlyList<Product> GetAll()
        {
            return _products.AsReadOnly();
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