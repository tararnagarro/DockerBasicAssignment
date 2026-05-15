using DockerBasicAssignment.Models;

namespace DockerBasicAssignment.Services
{
    public interface IProductService
    {
        List<Product> GetProducts();

        Product GetProductById(int id);

        void AddProduct(Product product);

        bool UpdateProduct(int id, Product product);

        bool DeleteProduct(int id);
    }
}
