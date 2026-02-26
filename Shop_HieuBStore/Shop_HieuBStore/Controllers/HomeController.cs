using Microsoft.AspNetCore.Mvc;
using Shop_HieuBStore.Models;
using Shop_HieuBStore.Data;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace Shop_HieuBStore.Controllers;

public class HomeController : Controller
{
    private readonly Shop_HieuBStoreContext _context;
    private readonly ILogger<HomeController> _logger;

    public HomeController(Shop_HieuBStoreContext context, ILogger<HomeController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        var featuredProducts = _context.Products.Take(4).ToList();
        return View(featuredProducts);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
