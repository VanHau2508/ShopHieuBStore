using Microsoft.AspNetCore.Mvc;
using Shop_HieuBStore.Models;
using Shop_HieuBStore.Data;
using System.Linq;

namespace Shop_HieuBStore.Controllers
{
    public class BaiVietController : Controller
    {
        private readonly Shop_HieuBStoreContext _context;

        public BaiVietController(Shop_HieuBStoreContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var dsBaiViet = _context.BaiViet.OrderByDescending(b => b.NgayDang).ToList();
            return View(dsBaiViet);
        }

        public IActionResult Details(int id)
        {
            var baiViet = _context.BaiViet.FirstOrDefault(b => b.Id == id);
            if (baiViet == null) return NotFound();
            return View(baiViet);
        }
    }
}
