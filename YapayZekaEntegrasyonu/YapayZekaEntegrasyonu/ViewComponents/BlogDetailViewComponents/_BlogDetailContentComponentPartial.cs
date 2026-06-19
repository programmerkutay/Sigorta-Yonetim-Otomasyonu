using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogDetailViewComponents
{
    public class _BlogDetailContentComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogDetailContentComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            var values = _context.Makalelers.Where(x=>x.MakaleId == id).Include(y=>y.AppUser).Include(z=>z.Kategori).FirstOrDefault();
            ViewBag.CommentCount=_context.Comments.Where(x=>x.MakaleId == id).Count();
            return View(values);

        }
    }
}
