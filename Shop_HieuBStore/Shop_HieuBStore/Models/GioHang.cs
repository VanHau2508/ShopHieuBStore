using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shop_HieuBStore.Models
{
    [Table("GIOHANG")]
    public class GioHang
    {
        [Key]
        public int MaGH { get; set; }

        [Required]
        public int MaKhachHang { get; set; }

        [Required]
        public int MaSP { get; set; }

        [Required]
        public string TenSP { get; set; } = string.Empty;

        [Required]
        public int MaLoai { get; set; }

        [Required]
        public int SoLuong { get; set; }

        public decimal? DonGia { get; set; }

        public DateTime NgayThem { get; set; }
            
        [ForeignKey("MaSP")]
        public virtual Product? SanPham { get; set; }

        [ForeignKey("MaKhachHang")]
        public virtual KHACHHANG? KhachHang { get; set; }

        [ForeignKey("MaLoai")]
        public virtual Category? LoaiSanPham { get; set; }

        internal static decimal Sum(Func<object, object> value)
        {
            throw new NotImplementedException();
        }
    }
}
