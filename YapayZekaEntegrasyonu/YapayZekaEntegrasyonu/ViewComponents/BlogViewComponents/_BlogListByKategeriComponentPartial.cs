using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogListByKategeriComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogListByKategeriComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            var values = _context.Makalelers.Where(y => y.KategoriId == id).Include(x => x.Kategori).Include(z=>z.AppUser).ToList();
            return View(values);
        }
    }
}
