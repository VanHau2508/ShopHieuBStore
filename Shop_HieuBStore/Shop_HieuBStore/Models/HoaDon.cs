using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Shop_HieuBStore.Models
{
    [Table("HOADON")]
    public class HoaDon
    {
        [Key]
        public int MaHD { get; set; }

        public int MaKhachHang { get; set; }

        public DateTime NgayLap { get; set; }

        public decimal TongTien { get; set; }

        [ForeignKey("MaKhachHang")]
        public KHACHHANG? KhachHang { get; set; }

        public virtual ICollection<ChitietHoadon>? ChiTietHoaDon { get; set; }
    }
}
