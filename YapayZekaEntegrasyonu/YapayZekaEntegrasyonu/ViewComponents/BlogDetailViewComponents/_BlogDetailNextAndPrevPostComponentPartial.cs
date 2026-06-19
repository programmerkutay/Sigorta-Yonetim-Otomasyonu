using Microsoft.AspNetCore.Mvc;
using System.Linq;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogDetailViewComponents
{
    public class _BlogDetailNextAndPrevPostComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogDetailNextAndPrevPostComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            var prevArticle = _context.Makalelers
                .Where(x => x.MakaleId < id)
                .OrderByDescending(x => x.MakaleId)
                .Select(x => new { x.MakaleId, x.Baslik })
                .FirstOrDefault();

            var nextArticle = _context.Makalelers
                .Where(x => x.MakaleId > id)
                .OrderBy(x => x.MakaleId)
                .Select(x => new { x.MakaleId, x.Baslik })
                .FirstOrDefault();

            ViewBag.PrevId = prevArticle?.MakaleId;
            ViewBag.PrevArticleTitle = prevArticle?.Baslik ?? "Önceki Makale Yok";

            ViewBag.NextId = nextArticle?.MakaleId;
            ViewBag.NextArticleTitle = nextArticle?.Baslik ?? "Sonraki Makale Yok";

            return View();
        }
    }
}