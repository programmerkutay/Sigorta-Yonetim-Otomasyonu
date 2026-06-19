using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogKategoriComponentPartial:ViewComponent
    {
        private readonly AIContext _context;

        public _BlogKategoriComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            //var values = _context.Kategorilers.ToList();
            var categories = _context.Kategorilers
                                     .Select(c => new CategoryArticleCountViewModel
                                     {
                                         KategoriId = c.KategoriId,
                                         KategoriAdi = c.KategoriName,
                                         ArticleCount = c.Makales.Count()
                                     }).ToList();
            return View(categories);
        }
    }
}
