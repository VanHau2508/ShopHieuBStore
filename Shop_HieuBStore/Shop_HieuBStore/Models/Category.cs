using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Shop_HieuBStore.Models
{
    [Table("LOAISP")]
    public class Category 
    {

        [Key]
        [Column("MaLoai")]
        public int CategoryId { get; set; }
        [Column("TenLoai")]
        public string CategoryName { get; set; } = string.Empty;
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public static implicit operator Category(List<Category> v)
        {
            throw new NotImplementedException();
        }
    }
}
    