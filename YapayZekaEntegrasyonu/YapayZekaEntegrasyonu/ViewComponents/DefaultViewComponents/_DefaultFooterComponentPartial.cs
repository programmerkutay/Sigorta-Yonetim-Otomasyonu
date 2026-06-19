using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultFooterComponentPartial :ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultFooterComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.aciklama =_context.IletisimBilgileris.Select(x=>x.Aciklama).FirstOrDefault();
            ViewBag.telefon = _context.IletisimBilgileris.Select(x=>x.Telefon).FirstOrDefault();
            ViewBag.mail = _context.IletisimBilgileris.Select(x=>x.Email).FirstOrDefault();
            ViewBag.adres = _context.IletisimBilgileris.Select(x=>x.Adres).FirstOrDefault();
            return View();
        }
    }
}
