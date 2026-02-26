using Microsoft.AspNetCore.Mvc;
using Shop_HieuBStore.Models;
using Shop_HieuBStore.Data;
using System.Linq;

namespace Shop_HieuBStore.Controllers
{
    public class GioHangController : Controller
    {
        private readonly Shop_HieuBStoreContext _context;

        public GioHangController(Shop_HieuBStoreContext context)
        {
            _context = context;
        }

        // Hiển thị giỏ hàng của 1 khách hàng
        public IActionResult Index()
        {
            int? maKhachHang = HttpContext.Session.GetInt32("MaKH");

            if (maKhachHang == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            } 
            else
            {
                var gioHang = _context.GioHang
                    .Where(g => g.MaKhachHang == maKhachHang)
                    .ToList();

                ViewBag.TongTien = gioHang.Sum(x => x.SoLuong * x.DonGia);

                return View(gioHang);
            }
        }

        // Thêm sản phẩm vào giỏ
        public IActionResult ThemVaoGio(int MaSP, int soLuong = 1)
        {
            int maKhachHang = HttpContext.Session.GetInt32("MaKH") ?? 0;

            if (maKhachHang == 0)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }
            else
            {
                var sanPham = _context.Products.FirstOrDefault(sp => sp.Id == MaSP);
                if (sanPham == null)
                    return NotFound();

                var gioHangItem = new GioHang
                {
                    MaKhachHang = maKhachHang,
                    MaSP = sanPham.Id,
                    TenSP = sanPham.Name,
                    MaLoai = sanPham.CategoryId,
                    SoLuong = soLuong,
                    DonGia = sanPham.Price,
                    NgayThem = DateTime.Now
                };

                _context.GioHang.Add(gioHangItem);
                _context.SaveChanges();

                return RedirectToAction("Index","GioHang");
            }

        }

        // Xoá khỏi giỏ
        public IActionResult Xoa(int id)
        {
            var item = _context.GioHang.FirstOrDefault(g => g.MaGH == id);
            if (item != null)
            {
                _context.GioHang.Remove(item);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}

