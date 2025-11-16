using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;

namespace _24dh113630_LTW.Controllers
{
    public class AccountController : Controller
    {
        MyStoreEntities db = new MyStoreEntities();

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User user, Customer customer)
        {
            if (ModelState.IsValid)
            {
                var check = db.Users.FirstOrDefault(s => s.Username == user.Username);

                if (check == null)
                {
                    // 1. Tạo tài khoản User
                    user.UserRole = "C";
                    db.Users.Add(user);
                    db.SaveChanges();

                    // 2. Tạo thông tin Customer
                    customer.Username = user.Username;
                    db.Customers.Add(customer);
                    db.SaveChanges();

                    ViewBag.Success = "Đăng ký thành công! Vui lòng đăng nhập.";

                    // Chuyển hướng sang trang đăng nhập luôn cho tiện
                    return RedirectToAction("Login");
                }
                else
                {
                    ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                    return View();
                }
            }
            return View();
        }

        // --- PHẦN MỚI THÊM: ĐĂNG NHẬP & ĐĂNG XUẤT ---

        // GET: Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User user)
        {
            // Kiểm tra Username và Password
            var check = db.Users.Where(s => s.Username == user.Username && s.Password == user.Password).FirstOrDefault();

            if (check == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }
            else
            {
                // Đăng nhập thành công -> Lưu Session
                Session["User"] = check;

                // Kiểm tra quyền để chuyển hướng
                if (check.UserRole == "A")
                {
                    return RedirectToAction("Index", "Products"); // Admin về trang quản lý
                }
                else
                {
                    return RedirectToAction("Index", "Home"); // Khách về trang chủ
                }
            }
        }

        // GET: Account/Logout
        public ActionResult Logout()
        {
            Session.Remove("User");
            return RedirectToAction("Index", "Home");
        }
    }
}