using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _24dh113630_LTW.Models 
{
    public class CartItem
    {
        // Khai báo Database để lấy dữ liệu
        MyStoreEntities db = new MyStoreEntities();

        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }

        // Tính thành tiền = Giá * Số lượng
        public decimal TotalPrice
        {
            get { return Quantity * ProductPrice; }
        }

        // Hàm khởi tạo: Truyền ID vào -> Tự lấy thông tin sản phẩm
        public CartItem(int id)
        {
            this.ProductID = id;
            // Tìm sản phẩm trong DB
            var product = db.Products.Single(n => n.ProductID == id);

            this.ProductName = product.ProductName;
            this.ProductImage = product.ProductImage;
            // Lưu ý: Giá bán ở đây ta lấy luôn giá gốc, chưa xử lý khuyến mãi
            this.ProductPrice = product.ProductPrice;
            // Mặc định lúc mới thêm vào giỏ thì số lượng là 1
            this.Quantity = 1;
        }
    }
}