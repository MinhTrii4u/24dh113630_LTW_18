using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;
using System.Data.Entity; // <--- RẤT QUAN TRỌNG: Thư viện này cần thiết cho Include()

namespace _24dh113630_LTW.Controllers
{
    public class CustomersController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        // GET: Customers (Danh sách khách hàng)
        public ActionResult Index()
        {
            var customers = db.Customers.ToList();
            return View(customers);
        }

        // GET: Customers/Details/5 (Chi tiết + Lịch sử mua hàng)
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            // SỬA Ở ĐÂY: Dùng Include() để tải kèm danh sách đơn hàng (Orders)
            Customer customer = db.Customers
                .Include(c => c.Orders)
                .SingleOrDefault(c => c.CustomerID == id);

            if (customer == null)
            {
                return HttpNotFound();
            }
            return View(customer);
        }
    }
}