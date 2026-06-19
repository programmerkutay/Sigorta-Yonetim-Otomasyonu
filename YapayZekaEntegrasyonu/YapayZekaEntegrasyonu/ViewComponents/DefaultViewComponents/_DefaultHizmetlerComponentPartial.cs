using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultHizmetlerComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultHizmetlerComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Hizmetlers.ToList();
            return View(values);
        }
    }
}

//img/icon/sve-icon1.png