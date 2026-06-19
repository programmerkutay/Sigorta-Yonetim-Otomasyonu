using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{
    public class _DefaultYorumlarComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultYorumlarComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Yorumlars.ToList();
            return View(values);
        }
    }
}
