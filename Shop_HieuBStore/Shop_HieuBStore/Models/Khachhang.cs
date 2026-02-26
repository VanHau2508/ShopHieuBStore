using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("KHACHHANG")]
    public class KHACHHANG
    {
        [Key]
        public int MaKhachHang { get; set; }

        public string HoTen { get; set; } = string.Empty;
        public string DienThoai { get; set; } = string.Empty;

        public string DiaChi { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public int? Namsinh { get; set; }

        public string Tendangnhap { get; set; } = string.Empty;

        public string Matkhau { get; set; } = string.Empty;
    }

}
