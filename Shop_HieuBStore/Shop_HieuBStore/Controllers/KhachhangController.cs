using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_HieuBStore.Controllers;
using Shop_HieuBStore.Data;
using Shop_HieuBStore.Models;

public class KhachhangController : Controller
{
    private readonly Shop_HieuBStoreContext _context;

    public KhachhangController(Shop_HieuBStoreContext context)
    {
        _context = context;
    }

    // Đăng ký
    [HttpGet]
    public IActionResult Dangky() => View();

    [HttpPost]
    public IActionResult Dangky(KHACHHANG model)
    {
        if (ModelState.IsValid)
        {
            var existing = _context.KhachHangs.FirstOrDefault(kh => kh.Tendangnhap == model.Tendangnhap);
            if (existing != null)
            {
                ModelState.AddModelError("", "Tên đăng nhập đã tồn tại.");
                return View(model);
            }

            _context.KhachHangs.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Dangnhap");
        }

        return View(model);
    }

    // Đăng nhập
    [HttpGet]
    public IActionResult Dangnhap() => View();

    [HttpPost]
    public IActionResult Dangnhap(string tendangnhap, string matkhau)
    {
        var khachhang = _context.KhachHangs
            .FirstOrDefault(kh => kh.Tendangnhap == tendangnhap && kh.Matkhau == matkhau);

        if (khachhang != null)
        {
            HttpContext.Session.SetInt32("MaKH", khachhang.MaKhachHang);
            HttpContext.Session.SetString("HoTen", khachhang.HoTen);
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
        return View();
    }

    public IActionResult XacNhanDangXuat()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Dangxuat()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Dangnhap");
    }
}
