using OrderAPI.Model;

namespace OrderAPI.Repository
{
    public class OrderRepository
    {
        public List<Order>  GetAll()
        {
            return new List<Order>
            {
                new Order { Id = 1, ProductId = 1, Quantity = 2, TotalPrice = 20.0m, CustomerName = "Customer A" },
                new Order { Id = 2, ProductId = 2, Quantity = 1, TotalPrice = 20.0m, CustomerName = "Customer B" },
                new Order { Id = 3, ProductId = 3, Quantity = 3, TotalPrice = 90.0m, CustomerName = "Customer C" }
            };
        }
    }
}
