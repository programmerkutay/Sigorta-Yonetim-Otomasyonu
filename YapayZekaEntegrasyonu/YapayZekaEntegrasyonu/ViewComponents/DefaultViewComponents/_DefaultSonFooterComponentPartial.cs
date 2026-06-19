using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultSonFooterComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultSonFooterComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            var values = _context.Makalelers.OrderByDescending(x=>x.MakaleId)
                                                                     .Skip(3)
                                                                     .Take(3)
                                                                     .ToList();

            return View(values);
        }
    }
}
