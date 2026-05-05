using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductAPI.Repository;

namespace ProductAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductRepository _productRepository;
        public ProductController()
        {
            _productRepository = new ProductRepository();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProductsAsync()
        {
            return await Task.FromResult<IActionResult>(Ok(_productRepository.GetAll()));
        }
    }
}
