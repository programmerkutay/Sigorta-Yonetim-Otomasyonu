using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultSon3BlogComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultSon3BlogComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var makaleler = _context.Makalelers
                        .Include(z => z.AppUser)
                        .Include(y => y.Kategori)
                        .Take(3)
                        .ToList();
            return View(makaleler);
        }
    }
}
