using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultMobilMenuComponentPartial:ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultMobilMenuComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.email = _context.IletisimBilgileris.Select(x => x.Email).FirstOrDefault();
            ViewBag.telefon = _context.IletisimBilgileris.Select(x => x.Telefon).FirstOrDefault();
            return View();
        }
    }
}

