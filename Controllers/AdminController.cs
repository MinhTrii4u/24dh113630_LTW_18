using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;

namespace _24dh113630_LTW.Controllers
{
    public class AdminController : Controller
    {
        MyStoreEntities db = new MyStoreEntities();

        // GET: Admin Home (Dashboard)
        public ActionResult Index()
        {
            // 1. Thống kê doanh thu
            ViewBag.TongDoanhThu = db.Orders.Sum(n => n.TotalAmount);

            // 2. Thống kê đơn hàng
            ViewBag.TongDonHang = db.Orders.Count();

            // 3. Thống kê khách hàng
            ViewBag.TongThanhVien = db.Users.Count();

            // 4. Thống kê hàng tồn (Cái này trả nợ Checklist Quản lý kho)
            // Lấy danh sách các sản phẩm sắp hết hàng (Quantity <= 5)
            var hangSapHet = db.Products.Where(n => n.Quantity <= 5).ToList();

            return View(hangSapHet);
        }
    }
}