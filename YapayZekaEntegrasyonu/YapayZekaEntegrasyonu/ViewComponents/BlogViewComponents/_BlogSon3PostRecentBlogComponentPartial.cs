using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogSon3PostRecentBlogComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogSon3PostRecentBlogComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Makalelers.OrderByDescending(x=>x.MakaleId).Take(3).ToList();
            return View(values);
        }
    }
}
