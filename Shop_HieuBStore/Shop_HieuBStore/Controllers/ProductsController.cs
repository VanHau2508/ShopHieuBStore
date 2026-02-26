using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop_HieuBStore.Data;
using Shop_HieuBStore.Models;

namespace Shop_HieuBStore.Controllers
{
    public class ProductsController : Controller
    {
        private readonly Shop_HieuBStoreContext _context;
        public ProductsController(Shop_HieuBStoreContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string search, int? category, int? minPrice, int? maxPrice, string sortOrder, int page = 1)
        {

            var products = _context.Products.AsQueryable();

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                products = products.Where(p => p.Name.Contains(search));
            }

            // Lọc theo giá
            if (minPrice.HasValue && maxPrice.HasValue)
            {
                products = products.Where(p => p.Price >= minPrice && p.Price <= maxPrice);
            }

            if (category.HasValue)
            {
                products = products.Where(p => p.CategoryId == category.Value);
            }

            // Sắp xếp
            switch (sortOrder)
            {
                case "price_asc":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }

            int pageSize = 8;

            // Đếm tổng sản phẩm sau khi lọc
            var totalProducts = await products.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalProducts / pageSize);

            // Lấy dữ liệu phân trang
            var productsToShow = await products
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Gán ViewBag
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Categories = await _context.LOAISPs.ToListAsync();

            return View(productsToShow);
        }

        public IActionResult Category(int id)
        {
            var products = _context.Products
                .Where(p => p.CategoryId == id)
                .Include(p => p.Category)
                .ToList();

            return View("Index", products);
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
