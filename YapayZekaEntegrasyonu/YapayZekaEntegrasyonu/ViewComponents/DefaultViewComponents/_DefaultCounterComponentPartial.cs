using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultCounterComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultCounterComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.kategoriCount = _context.Kategorilers.Count();
            ViewBag.hizmetSayisi = _context.Hizmetlers.Count();
            ViewBag.musteriSayisi = _context.Users.Count();
            ViewBag.makaleSayisi = _context.Makalelers.Count();

            return View();
        }
    }
}
