using baitapbuoi2bai1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace baitapbuoi2bai1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return Content("Welcome to ASP.NET MVC");
        }

        public IActionResult About()
        {
            return Content("Tên sinh viên: Nguyễn Văn A");
        }

        public IActionResult Contact()
        {
            return Content("Email: nguyenvana@gmail.com");
        }
    }
}
