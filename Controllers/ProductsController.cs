using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT8rab.Controllers
{
   
        [ApiController]
        [Route("api/v1/[controller]")]
        [Authorize] //атрибут указан для всего контроллера - все методы требуют
      //  аутентификации
public class ProductsController : ControllerBase
        {
        [HttpGet("me")]
        [Authorize]
        public IActionResult Me()
        {
            return Ok(new
            {
                Login = User.Identity?.Name,
                IsAdmin = User.IsInRole("Admin")
            });
        }
        [HttpGet]
            [Authorize(Roles = "Admin")] // кроме авторизации, у пользователя должна
         //   быть назначена роль "Admin"

public IActionResult Index()
            {
                var products = new List<Product>
{
new Product { Id = 1, Name = "Product 1", Price = 100 },
new Product { Id = 2, Name = "Product 2", Price = 110 },
new Product { Id = 3, Name = "Product 3", Price = 120 }
};
                return Ok(products);
            }
        }
        public class Product
        {
            public required int Id { get; set; }
            public required string Name { get; set; }
            public double Price { get; set; }
        
    }
}
