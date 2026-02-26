using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Shop_HieuBStore.Data;
using Shop_HieuBStore.Models;
using Shop_HieuBStore.Areas.Admin.Models;

namespace Shop_HieuBStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductsController : Controller
    {
        private readonly Shop_HieuBStoreContext _context;
        public ProductsController(Shop_HieuBStoreContext context)
        {
            _context = context;
        }

        // GET: Admin/Products/Create
        public IActionResult Create()
        {
            ViewBag.Category = new SelectList(_context.LOAISPs.ToList(),"CategoryId", "CategoryName");
            ViewBag.NhaCungCap = new SelectList(_context.NhaCungCaps.ToList(), "SupplierId", "SupplierName");
            return View();
        }

        // POST: Admin/Products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AdminProductViewModel model, IFormFile ImageFile)
        {
            
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    Name = model.Name,
                    CategoryId = model.CategoryId ?? 0,
                    SupplierId = model.SupplierId ?? 0,
                    Price = model.Price,
                    ImageUrl = model.ImageUrl
                };
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        ImageFile.CopyTo(stream);
                    }
                    product.ImageUrl = "/images/" + uniqueFileName;
                }
                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            // Nếu có lỗi, load lại dropdown với giá trị đã chọn
            ViewBag.Category = new SelectList(_context.LOAISPs.ToList(), "CategoryId", "CategoryName",model.CategoryId);
            ViewBag.NhaCungCap = new SelectList(_context.NhaCungCaps.ToList(), "SupplierId", "SupplierName",model.SupplierId);
            return View(model);
        }

        // GET: Admin/Products/Edit
        public IActionResult Edit(int? id, AdminProductViewModel model)
        {
            if (id == null) return NotFound();

            var product = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            // Sử dụng đúng tên DbSet: LOAISPs và NhaCungCaps
            ViewBag.Category = new SelectList(_context.LOAISPs, "CategoryId", "CategoryName", model.CategoryId);
            ViewBag.NhaCungCap = new SelectList(_context.NhaCungCaps, "SupplierId", "SupplierName", model.SupplierId);

            return View(model);
        }

        // POST: Admin/Products/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AdminProductViewModel model, IFormFile ImageFile)
        {
            if (id != model.Id) return NotFound();
            if (ModelState.IsValid)
            {
                try
                {
                    if (ImageFile != null && ImageFile.Length > 0)
                    {
                        string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
                        if (!Directory.Exists(uploadsFolder))
                            Directory.CreateDirectory(uploadsFolder);
                        string uniqueFileName = Guid.NewGuid() + "_" + Path.GetFileName(ImageFile.FileName);
                        string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            ImageFile.CopyTo(stream);
                        }
                        model.ImageUrl = "/images/" + uniqueFileName;
                    }
                    _context.Update(model);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == model.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            // Nếu có lỗi, load lại dropdown với giá trị đã chọn
            ViewBag.Category = new SelectList(_context.LOAISPs, "CategoryId", "CategoryName", model.CategoryId);
            ViewBag.NhaCungCap = new SelectList(_context.NhaCungCaps, "SupplierId", "SupplierName", model.SupplierId);
            return View(model);
        }

        // GET: Admin/Products/Index
        public IActionResult Index()
        {
            var products = _context.Products.ToList();
            return View(products);
        }

        // GET: Admin/Products/Delete
        public ActionResult Delete(int? id)
        {
            if (id == null) return NotFound();
            var product = _context.Products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }

        // POST: Admin/Products/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Products/Details
        public IActionResult Details(int? id)
        {
            if (id == null) return NotFound();
            var product = _context.Products.FirstOrDefault(m => m.Id == id);
            if (product == null) return NotFound();
            return View(product);
        }
        public IActionResult Test()
        {
            return Content("Test Area Routing OK");
        }
    }
}