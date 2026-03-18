using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;


namespace Sam_Nam_Tu.Controllers
{
    public class ProductController : Controller
    {
        

        public ActionResult Index(string searchString) 
        {
            var data = from p in Models.Data.SeedData.Products
                       join c in Models.Data.SeedData.Categories on p.CategoryId equals c.CategoryId
                       select new Models.ProductViewModel
                       {
                           ProductId = p.ProductId,
                           ProductName = p.ProductName,
                           Price = p.Price,
                           CategoryName = c.CategoryName
                       };
            if (!string.IsNullOrEmpty(searchString))
            {
                var keyword = searchString.Trim().ToLower();
                data = data.Where(p => p.ProductName.ToLower().Contains(keyword));
            }

            // 3. Giữ lại chữ đang tìm trên thanh công cụ 
            ViewData["CurrentFilter"] = searchString;
            return View(data.ToList());
        }
        // GET: ProductController/Details/5
        public ActionResult Details(int id)
        {
            var product = Models.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) // Thêm dòng này để chặn lỗi nếu không tìm thấy sản phẩm
            {
                return NotFound();
            }

            var category = Models.Data.SeedData.Categories.FirstOrDefault(c => c.CategoryId == product.CategoryId);
            var productViewModel = new Models.ProductViewModel
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                Price = product.Price,
                CategoryName = category?.CategoryName
            };
            return View(productViewModel);
        }
        // GET: ProductController/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(Models.Data.SeedData.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Models.Product product) // Đón dữ liệu từ form gửi lên
        {
            try
            {
                // 1. Thêm sản phẩm vừa nhập vào danh sách ảo (SeedData)
                Models.Data.SeedData.Products.Add(product);

                // 2. Lưu xong thì tự động chuyển hướng về trang Index để xem kết quả
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                // Nếu có lỗi xảy ra thì hiển thị lại form
                ViewBag.CategoryId = new SelectList(Models.Data.SeedData.Categories, "CategoryId", "CategoryName");
                return View();
            }
        }
        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            var product = Models.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can chinh sua theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
            //Neu tim thay san pham, hien thi form chinh sua san pham va truyen danh sach danh muc de nguoi dung chon lai neu muon thay doi danh muc cua san pham
            ViewBag.CategoryId = new SelectList(Models.Data.SeedData.Categories, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Models.Product product)
        {
            try
            {
                var existingProduct = Models.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);
                if (existingProduct == null) return NotFound();

                // Cập nhật thông tin mới
                existingProduct.ProductName = product.ProductName;
                existingProduct.Price = product.Price;
                existingProduct.CategoryId = product.CategoryId;

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                ViewBag.CategoryId = new SelectList(Models.Data.SeedData.Categories, "CategoryId", "CategoryName", product.CategoryId);
                return View(product);
            }
        }
        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            var product = Models.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu khong tim thay san pham, tra ve trang loi 404 Not Found
            {
                return NotFound();
            }
            return View(product);
        }
        // POST: ProductController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var product = Models.Data.SeedData.Products.FirstOrDefault(p => p.ProductId == id);//Tim san pham can xoa theo id
            if (product == null)//Neu ko tim thay san pham, hien thi 404
            {
                return NotFound();
            }
            Models.Data.SeedData.Products.Remove(product);//Xoa san pham khoi danh sach san pham
            return RedirectToAction(nameof(Index));

        }


    }
}
