using ProductAPI.Model;

namespace ProductAPI.Repository
{
    public class ProductRepository
    {
        public List<Product> GetAll()
        {
            return new List<Product>
            {
                new Product { Id = 1, ProductName = "Product 1", UnitPrice = 10.0m, Quantity = 100 },
                new Product { Id = 2, ProductName = "Product 2", UnitPrice = 20.0m, Quantity = 200 },
                new Product { Id = 3, ProductName = "Product 3", UnitPrice = 30.0m, Quantity = 300 }
            };
        }
    }
}
