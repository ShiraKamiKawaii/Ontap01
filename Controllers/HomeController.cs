using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Ontap01.Data;
using Ontap01.Models;
using System.Diagnostics;

namespace Ontap01.Controllers
{
    public class HomeController : Controller
    {
        private readonly HangHoaContext _context;

        public HomeController(HangHoaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            await SetCategoriesAsync();
            var productsQuery = _context.HangHoas
                .Include(hangHoa => hangHoa.LoaiHang)
                .Where(hangHoa => hangHoa.Gia >= 100);

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(hangHoa => hangHoa.MaLoai == categoryId.Value);
            }

            var products = await productsQuery.AsNoTracking().ToListAsync();

            ViewData["Title"] = "Sản phẩm - Nguyễn Long Chi Hân";
            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Products(int? categoryId)
        {
            var productsQuery = _context.HangHoas
                .Include(hangHoa => hangHoa.LoaiHang)
                .Where(hangHoa => hangHoa.Gia >= 100);

            if (categoryId.HasValue)
            {
                productsQuery = productsQuery.Where(hangHoa => hangHoa.MaLoai == categoryId.Value);
            }

            var products = await productsQuery
                .AsNoTracking()
                .ToListAsync();

            return PartialView("_NguyenLongChiHan_MainContent", products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await SetCategoriesAsync();
            ViewData["Title"] = "Thêm hàng hóa - Nguyễn Long Chi Hân";
            return View(new HangHoa());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLoai,TenHang,Gia,Anh")] HangHoa hangHoa)
        {
            await SetCategoriesAsync();
            if (!await _context.LoaiHangs.AnyAsync(loaiHang => loaiHang.MaLoai == hangHoa.MaLoai))
            {
                ModelState.AddModelError(nameof(hangHoa.MaLoai), "Loại hàng không hợp lệ.");
            }

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Thêm hàng hóa - Nguyễn Long Chi Hân";
                return View(hangHoa);
            }

            _context.HangHoas.Add(hangHoa);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task SetCategoriesAsync()
        {
            ViewBag.Categories = await _context.LoaiHangs
                .AsNoTracking()
                .OrderBy(loaiHang => loaiHang.TenLoai)
                .ToListAsync();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
