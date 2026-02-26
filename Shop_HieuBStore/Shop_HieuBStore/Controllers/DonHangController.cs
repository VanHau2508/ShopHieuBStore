using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_HieuBStore.Data;
using Shop_HieuBStore.Models;

namespace Shop_HieuBStore.Controllers
{
    public class DonHangController : Controller
    {
        private readonly Shop_HieuBStoreContext _context;
        public DonHangController(Shop_HieuBStoreContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [HttpPost]
        public IActionResult ThanhToan()
        {
            int? maKH = HttpContext.Session.GetInt32("MaKH");

            if (maKH == null)
            {
                return RedirectToAction("DangNhap", "KhachHang");
            }

            // Lấy danh sách sản phẩm trong giỏ
            var gioHang = _context.GioHang
            .AsNoTracking()
            .Where(g => g.MaKhachHang == maKH)
            .ToList();

            if (!gioHang.Any())
            {
                TempData["Message"] = "Giỏ hàng rỗng.";
                return RedirectToAction("Index", "GioHang");
            }

            decimal tongTien = gioHang.Sum(g => g.SoLuong * (g.DonGia ?? 0));

            var hoaDon = new HoaDon
            {
                MaKhachHang = maKH.Value,
                NgayLap = DateTime.Now,
                TongTien = tongTien
            };

            _context.HoaDon.Add(hoaDon);
            _context.SaveChanges();

            var danhSachChiTiet = gioHang.Select(item => new ChitietHoadon
            {
                MaHD = hoaDon.MaHD,
                MaSP = item.MaSP,
                SoLuong = item.SoLuong,
                DonGia = item.DonGia ?? 0
            }).ToList();

            _context.ChiTietHoaDon.AddRange(danhSachChiTiet);
            _context.SaveChanges();

            _context.GioHang.RemoveRange(gioHang);
            _context.SaveChanges();

            TempData["Message"] = "Đặt hàng thành công!";
            return RedirectToAction("ThanhToanThanhCong", "GioHang");
        }


        public IActionResult ThanhToanThanhCong()
        {
            return View();
        }
        public IActionResult DonHangDaDat()
        {
            int? maKH = HttpContext.Session.GetInt32("MaKH");
            if (maKH == null)
                return RedirectToAction("DangNhap", "KhachHang");

            var hoaDons = _context.HoaDon
                .Where(h => h.MaKhachHang == maKH)
                .Include(h => h.ChiTietHoaDon!)
                    .ThenInclude(ct => ct.SanPham)
                .OrderByDescending(h => h.NgayLap)
                .ToList();

            return View(hoaDons);
        }

    }
}
