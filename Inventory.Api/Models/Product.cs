namespace Inventory.Api.Models
{
    public class Product
    {
        public int Id { get; }
        public string Name { get; } = string.Empty;
        public decimal Price { get; private set; }
        public int Quantity { get; private set; }

        public Product(int id, string name, decimal price, int quantity)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
        }
    }
}
