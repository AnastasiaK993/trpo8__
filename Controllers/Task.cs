using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
//using JWT8rab.Models;
namespace JWT8rab.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize] //
    public class Task : ControllerBase
    {
//        [HttpGet]
//        [Authorize(Roles = "Admin")] // кроме авторизации, у пользователя должна
//     //   быть назначена роль "Admin"
//public IActionResult Index()
//        {
//            var tasks = new List<Task>();//возвращает массив задач чела
//            return Ok(tasks);
//        }

//        [HttpGet]
//        [Authorize] 
//        public IActionResult Get()
//        {
//            var tasks = new List<Task>();//возвращает массив задач чела
//            return Ok(tasks);
//        }

//        [HttpGet]
//        [Authorize]
//        public IActionResult Post()
//        {
//            var tasks = new List<Task>();//возвращает массив задач чела
//            return Ok(tasks);
//        }
//        [HttpGet]
//        [Authorize]
//        public IActionResult Put()
//        {
//            var tasks = new List<Task>();//возвращает массив задач чела
//            return Ok(tasks);
//        }

//        [HttpGet]
//        [Authorize]
//        public IActionResult Delete()
//        {
//            var tasks = new List<Task>();//возвращает массив задач чела
//            return Ok(tasks);
//        }

//        [HttpGet]
//        [Authorize(Roles = "Admin")] // кроме авторизации, у пользователя должна
//                                     //   быть назначена роль "Admin"
     


//        [HttpGet("me")]
//        [Authorize]
//        public IActionResult Me()
//        {
//            return Ok(new
//            {
//                Login = User.Identity?.Name,
//                IsAdmin = User.IsInRole("Admin")
//            });
//        }
  }
  
}
