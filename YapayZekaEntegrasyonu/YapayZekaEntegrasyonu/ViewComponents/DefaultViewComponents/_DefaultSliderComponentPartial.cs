using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultSliderComponentPartial:ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultSliderComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Kaydiraks.ToList();
            return View(values);    
        }
    }
}
