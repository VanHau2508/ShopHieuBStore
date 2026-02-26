using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("CHITIETHOADON")]
    public class ChitietHoadon
    {
        public int MaHD { get; set; }
        public int MaSP { get; set; }

        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }

        public virtual HoaDon? HoaDon { get; set; }
        public virtual Product? SanPham { get; set; }
    }

}
