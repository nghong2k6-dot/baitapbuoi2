using Microsoft.AspNetCore.Mvc;

namespace baitapbuoi2bai1.Controllers
{
    public class HomeController1 : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to ASP.NET MVC");
        }

        public IActionResult About()
        {
            return Content("Tên sinh viên: Nguyen Van A");
        }

        public IActionResult Contact()
        {
            return Content("Email: nguyenvana@gmail.com");
        }
    }
}
