using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace _24dh113630_LTW.Models // <--- CHÚ Ý TÊN PROJECT CỦA BẠN Ở ĐÂY
{
    // 1. Metadata cho Category (Danh mục)
    [MetadataType(typeof(CategoryMetadata))]
public partial class Category
{
    internal sealed class CategoryMetadata
    {
        [Display(Name = "Mã danh mục")]
        public int CategoryID { get; set; }

        [Display(Name = "Tên danh mục")]
        [Required(ErrorMessage = "Vui lòng nhập tên danh mục")]
        [StringLength(100, ErrorMessage = "Tên danh mục không quá 100 ký tự")]
        public string CategoryName { get; set; }
    }
}

// 2. Metadata cho Product (Sản phẩm)
[MetadataType(typeof(ProductMetadata))]
public partial class Product
{
    internal sealed class ProductMetadata
    {
        [Display(Name = "Mã sản phẩm")]
        public int ProductID { get; set; }

        [Display(Name = "Tên sản phẩm")]
        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm")]
        [MinLength(5, ErrorMessage = "Tên sản phẩm phải dài hơn 5 ký tự")]
        public string ProductName { get; set; }

        [Display(Name = "Giá bán")]
        [Required(ErrorMessage = "Vui lòng nhập giá bán")]
        [Range(1000, double.MaxValue, ErrorMessage = "Giá bán tối thiểu là 1,000đ")]
        public decimal ProductPrice { get; set; }

            [Display(Name = "Mô tả sản phẩm")]
            [Required(ErrorMessage = "Vui lòng nhập mô tả sản phẩm")] 
            public string ProductDecription { get; set; }

            [Display(Name = "Ảnh đại diện")]
        public string ProductImage { get; set; }

        [Display(Name = "Số lượng tồn")]
        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(0, 10000, ErrorMessage = "Số lượng phải từ 0 đến 10,000")]
        public int Quantity { get; set; }

        [Display(Name = "Danh mục")]
        public int CategoryID { get; set; }
    }
}
}