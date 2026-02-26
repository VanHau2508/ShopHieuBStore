using System.ComponentModel.DataAnnotations;

namespace Shop_HieuBStore.Areas.Admin.Models
{
    public class AdminProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm bắt buộc")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Vui lòng chọn loại sản phẩm")]
        public int? CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn nhà cung cấp")]
        public int? SupplierId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        public decimal Price { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
