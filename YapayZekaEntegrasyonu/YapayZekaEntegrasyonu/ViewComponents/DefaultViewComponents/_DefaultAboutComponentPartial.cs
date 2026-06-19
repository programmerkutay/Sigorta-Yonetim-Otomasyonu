using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultAboutComponentPartial : ViewComponent
    {

        private readonly AIContext _context;
        public _DefaultAboutComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.baslik =_context.Hakkimdakilers.Select(x => x.Baslik).FirstOrDefault();
            ViewBag.aciklama =_context.Hakkimdakilers.Select(x => x.Aciklama).FirstOrDefault();
            ViewBag.ImageUrl =_context.Hakkimdakilers.Select(x => x.ImageUrl).FirstOrDefault();

            var hakkimdaMaddeleriValues =_context.HakkimdakiMaddelers.ToList();

            return View(hakkimdaMaddeleriValues);
        }
    }
}
