using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultTanitimVideosuComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultTanitimVideosuComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.TanitimVideos.ToList();
            return View(values);
        }
    }
}
