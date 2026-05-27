using Microsoft.AspNetCore.Mvc;

namespace baitapbuoi2bai2.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Detail(int? id)
        {
            if (id == null)
            {
                return Content("Lỗi: Chưa truyền Product ID");
            }

            return Content("Product ID = " + id);
        }

        public IActionResult Category(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return Content("Lỗi: Chưa truyền tên Category");
            }

            return Content("Category = " + name);
        }
    }
    }

