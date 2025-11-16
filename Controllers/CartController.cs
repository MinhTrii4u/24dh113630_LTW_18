using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _24dh113630_LTW.Models;

namespace _24dh113630_LTW.Controllers
{
    public class CartController : Controller
    {
        MyStoreEntities db = new MyStoreEntities();

        // 1. HÀM LẤY DỊCH VỤ GIỎ HÀNG
        public List<CartItem> LayGioHang()
        {
            List<CartItem> lstGioHang = Session["GioHang"] as List<CartItem>;
            if (lstGioHang == null)
            {
                lstGioHang = new List<CartItem>();
                Session["GioHang"] = lstGioHang;
            }
            return lstGioHang;
        }

        // 2. THÊM GIỎ HÀNG
        public ActionResult ThemGioHang(int ms, string url)
        {
            List<CartItem> lstGioHang = LayGioHang();
            CartItem sanpham = lstGioHang.Find(n => n.ProductID == ms);
            if (sanpham == null)
            {
                sanpham = new CartItem(ms);
                lstGioHang.Add(sanpham);
            }
            else
            {
                sanpham.Quantity++;
            }
            return RedirectToAction("GioHang");
        }

        // 3. XEM GIỎ HÀNG
        public ActionResult GioHang()
        {
            List<CartItem> lstGioHang = LayGioHang();
            ViewBag.TongSoLuong = TongSoLuong();
            ViewBag.TongTien = TongTien();
            return View(lstGioHang);
        }

        // 4. XÓA GIỎ HÀNG
        public ActionResult XoaGioHang(int maSP)
        {
            List<CartItem> lstGioHang = LayGioHang();
            CartItem sanpham = lstGioHang.SingleOrDefault(n => n.ProductID == maSP);
            if (sanpham != null)
            {
                lstGioHang.Remove(sanpham);
            }
            return RedirectToAction("GioHang");
        }

        // 5. CẬP NHẬT SỐ LƯỢNG
        public ActionResult CapNhatGioHang(int maSP, FormCollection f)
        {
            List<CartItem> lstGioHang = LayGioHang();
            CartItem sanpham = lstGioHang.SingleOrDefault(n => n.ProductID == maSP);

            if (sanpham != null)
            {
                int soLuongMoi = int.Parse(f["txtSoLuong"].ToString());
                sanpham.Quantity = soLuongMoi;
            }
            return RedirectToAction("GioHang");
        }

        // --- CÁC HÀM TÍNH TOÁN BỔ TRỢ ---
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<CartItem> lstGioHang = Session["GioHang"] as List<CartItem>;
            if (lstGioHang != null)
            {
                iTongSoLuong = lstGioHang.Sum(n => n.Quantity);
            }
            return iTongSoLuong;
        }

        private decimal TongTien()
        {
            decimal dTongTien = 0;
            List<CartItem> lstGioHang = Session["GioHang"] as List<CartItem>;
            if (lstGioHang != null)
            {
                dTongTien = lstGioHang.Sum(n => n.TotalPrice);
            }
            return dTongTien;
        }

        // ============================================
        // PHẦN MỚI THÊM: THANH TOÁN & ĐẶT HÀNG
        // ============================================

        // 6. HÀM ĐẶT HÀNG (Lưu vào Database)
        public ActionResult DatHang()
        {
            // Kiểm tra đăng nhập
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy giỏ hàng
            List<CartItem> lstGioHang = LayGioHang();
            if (lstGioHang == null || lstGioHang.Count == 0)
            {
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông tin khách hàng
            User user = Session["User"] as User;
            Customer kh = db.Customers.FirstOrDefault(k => k.Username == user.Username);

            // A. LƯU ĐƠN HÀNG (Bảng Order)
            Order ddh = new Order();
            ddh.CustomerID = kh.CustomerID;
            ddh.OrderDate = DateTime.Now;
            ddh.PaymentStatus = "Chờ thanh toán";
            ddh.AddressDelivery = kh.CustomerAddress;
            ddh.TotalAmount = lstGioHang.Sum(n => n.TotalPrice);

            db.Orders.Add(ddh);
            db.SaveChanges(); // Lưu để tạo OrderID

            // B. LƯU CHI TIẾT & TRỪ KHO
            foreach (var item in lstGioHang)
            {
                // Lưu chi tiết (Bảng OrderDetail)
                OrderDetail ct = new OrderDetail();
                ct.OrderID = ddh.OrderID;
                ct.ProductID = item.ProductID;
                ct.Quantity = item.Quantity;
                ct.UnitPrice = item.ProductPrice;
                db.OrderDetails.Add(ct);

                // Trừ số lượng tồn kho (Bảng Product) - YÊU CẦU CHECKLIST
                Product sanpham = db.Products.Find(item.ProductID);
                if (sanpham != null)
                {
                    sanpham.Quantity -= item.Quantity;
                }
            }

            db.SaveChanges(); // Lưu tất cả thay đổi

            // C. XÓA GIỎ HÀNG
            Session["GioHang"] = null;

            // D. CHUYỂN ĐẾN TRANG THÔNG BÁO
            return RedirectToAction("DatHangThanhCong");
        }

        // 7. TRANG THÔNG BÁO THÀNH CÔNG
        public ActionResult DatHangThanhCong()
        {
            return View();
        }
    }
}