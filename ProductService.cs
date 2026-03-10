ProductService.cs
using System.Collections.Generic;
using System.Linq;

namespace ProductManagerAI
{
    public class ProductService
    {
        private List<Product> _products = new List<Product>();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public List<Product> GetProducts()
        {
            return _products;
        }

        public decimal GetTotalValue()
        {
            return _products.Sum(p => p.Price * p.Quantity);
        }
    }
}