using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogDetailViewComponents
{
    public class _BlogDetailYazarHakkindaComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogDetailYazarHakkindaComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            string appUserId  = _context.Makalelers
                .Where(x => x.MakaleId == id)
                .Select(y => y.AppUserId)
                .FirstOrDefault();

            var userValue=_context.Users.Where(x => x.Id == appUserId).FirstOrDefault();

            return View(userValue);
        }
    }
}
