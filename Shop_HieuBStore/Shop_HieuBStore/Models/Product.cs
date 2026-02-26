using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("SANPHAM")]
    public class Product
    {
        [Key]
        [Column("MaSP")]
        public int Id { get; set; }

        [Column("TenSP")]
        public string Name { get; set; } = string.Empty;

        [Column("MoTa")]
        public string Description { get; set; } = string.Empty;

        [Column("DonGia")]
        public decimal Price { get; set; }

        [Column("HinhAnh")]
        public string ImageUrl { get; set; } = string.Empty;

        [Column("MaLoai")]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category? Category { get; set; }
        [Column("MaNCC")]
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public virtual NhaCungCap? Supplier { get; set; }

        public virtual ICollection<ChitietHoadon>? ChiTietHoaDon { get; set; }
    }
}
