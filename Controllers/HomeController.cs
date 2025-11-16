using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;
using PagedList; // <--- BẮT BUỘC PHẢI CÓ THƯ VIỆN NÀY (Cài NuGet: PagedList.Mvc)

namespace _24dh113630_LTW.Controllers
{
    public class HomeController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // ==========================================
        // TRANG CHỦ: TÌM KIẾM + PHÂN TRANG
        // searchString: Từ khóa tìm kiếm nhập từ View
        // page: Số trang hiện tại
        // ==========================================
        public ActionResult Index(string searchString, int? page)
        {
            // 1. Tạo truy vấn ban đầu (chưa thực thi ngay)
            var products = db.Products.AsQueryable();

            // 2. Xử lý Tìm kiếm (Nếu có từ khóa)
            if (!String.IsNullOrEmpty(searchString))
            {
                // Lọc sản phẩm có tên chứa từ khóa
                products = products.Where(s => s.ProductName.Contains(searchString));
            }

            // 3. Xử lý Phân trang
            // Bắt buộc phải Sắp xếp trước khi phân trang (VD: Sắp xếp giảm dần theo ID)
            var sortedProducts = products.OrderByDescending(n => n.ProductID);

            int pageSize = 4; // Số lượng sản phẩm mỗi trang (4 cái)
            int pageNumber = (page ?? 1); // Nếu page = null thì mặc định là trang 1

            // Trả về danh sách đã phân trang (PagedList)
            return View(sortedProducts.ToPagedList(pageNumber, pageSize));
        }

        // TRANG CHI TIẾT: Hiện thông tin 1 sản phẩm
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            Product product = db.Products.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }
            return View(product);
        }

        // HÀM LẤY MENU TỪ DATABASE (Partial View)
        public ActionResult MenuCategory()
        {
            var categories = db.Categories.ToList();
            return PartialView("_MenuCategory", categories);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}