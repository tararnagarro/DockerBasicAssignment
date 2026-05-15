using DockerBasicAssignment.Database;
using DockerBasicAssignment.Models;
using Microsoft.EntityFrameworkCore;

namespace DockerBasicAssignment.Services
{
    public class ProductService : IProductService
    {
        private readonly ProductDbContext _productDbContext;

        private readonly List<Product> _products;
        public ProductService(ProductDbContext productDbContext)
        {
            this._productDbContext = productDbContext;
            _products = new List<Product>
                {
                    new Product
                    {
                        ProductId = 1,
                        ProductName = "Phone"
                    },
                    new Product
                    {
                        ProductId = 2,
                        ProductName = "Laptop"
                    }
                };
        }

        public List<Product> GetProducts()
        {
          //  return await _productDbContext.Products.ToListAsync();
            return _products;
        }

        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(x => x.ProductId == id);
        }

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public bool UpdateProduct(int id, Product product)
        {
            var existingProduct = _products.FirstOrDefault(x => x.ProductId == id);

            if (existingProduct == null)
            {
                return false;
            }

            existingProduct.ProductName = product.ProductName;

            return true;
        }

        public bool DeleteProduct(int id)
        {
            var product = _products.FirstOrDefault(x => x.ProductId == id);

            if (product == null)
            {
                return false;
            }

            _products.Remove(product);

            return true;
        }
    }
}
