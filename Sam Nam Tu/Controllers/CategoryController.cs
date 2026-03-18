using Microsoft.AspNetCore.Mvc;
using Sam_Nam_Tu.Models;
using System.Linq; 

namespace Sam_Nam_Tu.Controllers
{
    public class CategoryController : Controller

    {
        public static List<Category> categories = new List<Category>
        {
            new Category{CategoryId=1, CategoryName="Điện Thoại "},
            new Category{CategoryId=2, CategoryName="Máy tính "},
            new Category{CategoryId=3, CategoryName="Đèn pin "}
        };
        public IActionResult Index()

        {
            return View(categories);
        }
        [HttpGet] 
        public IActionResult Create() 
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Category obj)
        {
            obj.CategoryId = categories.Any() ? categories.Max(c => c.CategoryId) + 1 : 1;
            categories.Add(obj); // Thêm vào danh sách
            return RedirectToAction("Index"); // Lưu xong tự quay về trang chủ
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            // Tìm sản phẩm có ID khớp với ID được truyền vào
            var sp = categories.FirstOrDefault(c => c.CategoryId == id);
            if (sp == null) return NotFound();
            return View(sp); // Đẩy thông tin cũ ra form để sửa
        }

        [HttpPost]
        public IActionResult Edit(Category obj)
        {
            var sp = categories.FirstOrDefault(c => c.CategoryId == obj.CategoryId);
            if (sp != null)
            {
                sp.CategoryName = obj.CategoryName; // Cập nhật tên mới
            }
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var sp = categories.FirstOrDefault(c => c.CategoryId == id);
            if (sp == null) return NotFound();
            return View(sp); // Hiển thị trang hỏi "Bạn có chắc muốn xóa không?"
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var sp = categories.FirstOrDefault(c => c.CategoryId == id);
            if (sp != null)
            {
                categories.Remove(sp); // Xóa sổ khỏi danh sách
            }
            return RedirectToAction("Index");
        }
    }
}
