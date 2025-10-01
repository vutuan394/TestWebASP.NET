using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using K23CNT3_PhamVanLuc_2310900059.Data;

namespace K23CNT3_PhamVanLuc_2310900059.Components
{
    // Tên ViewComponent: TinTucMoi
    // Cách gọi: @await Component.InvokeAsync("TinTucMoi")
    public class TinTucMoiViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public TinTucMoiViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var tinTuc = await _context.TinTuc
                .Where(t => t.TrangThai)
                .OrderByDescending(t => t.NgayDang)
                .Take(3)
                .ToListAsync();

            return View(tinTuc);
        }
    }
}