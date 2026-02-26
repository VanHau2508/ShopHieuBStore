using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("NHACUNGCAP")]
    public class NhaCungCap
    {
        [Key]
        [Column("MaNCC")]
        public int SupplierId { get; set; }

        [Column("TenNCC")]
        public string SupplierName { get; set; } = string.Empty;

        [Column("DiaChi")]
        public string Address { get; set; } = string.Empty;

        [Column("SoDienThoai")]
        public string Phone { get; set; } = string.Empty;

        // Nếu muốn lấy danh sách các sản phẩm của NCC này:
        public virtual ICollection<Product>? Products { get; set; }
    }
}