using Inventory.Api.DTOs;
using Inventory.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly List<Product> _products =
            new List<Product> {
                new Product(1, "Milk", 500m, 20),
                new Product(2, "Bread", 250m, 30),
                new Product(3, "Cheese", 1500m, 15)
            };
        [HttpGet]
        public IActionResult GetProducts()
        {
            return Ok(_products);
        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            foreach (var product in _products)
            {
                if (product.Id == id)
                {
                    return Ok(product);
                }
            }
            return NotFound();
        }
        [HttpPost]
        public IActionResult Create([FromBody] CreateProductDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name))
                return BadRequest("Product name is required.");
            if (dto.Price <= 0)
                return BadRequest("Product price must be a positive value.");
            if (dto.Quantity < 0)
                return BadRequest("Product quantity cannot be negative.");
            return Ok(dto);
        }
    }
}