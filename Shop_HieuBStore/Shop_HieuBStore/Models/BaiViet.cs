using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("BAIVIET")]
    public class BaiViet
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tiêu đề")]
        public string TieuDe { get; set; } = String.Empty;

        [Display(Name = "Mô tả")]
        public string MoTa { get; set; } = String.Empty;

        [Display(Name = "Nội dung")]
        public string NoiDung { get; set; } = String.Empty;

        [Display(Name = "Ảnh")]
        public string Anh { get; set; } = String.Empty;

        [Display(Name = "Ngày đăng")]
        public DateTime NgayDang { get; set; }
    }
}
