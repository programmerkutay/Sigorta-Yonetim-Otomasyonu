using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardSubWidgetsComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardSubWidgetsComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            ViewBag.totalKategori = _context.Kategorilers.Count();
            ViewBag.totalMakale = _context.Makalelers.Count();
            ViewBag.totalPolice = _context.Policies.Count();

            var starOfAy = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var StarOfNextAy = starOfAy.AddMonths(1);
            ViewBag.totalPoliceByBuAy = _context.Policies.Where(x => x.CreatedDate>=starOfAy && x.CreatedDate<StarOfNextAy).Count();

            ViewBag.totalComment = _context.Comments.Count();
            ViewBag.totalUser = _context.Users.Count();
            ViewBag.totalAvgPolMik = _context.Policies.Average(x=>x.PremiumAmount);
            ViewBag.totalSonOdeme = _context.Revenues.OrderByDescending(x => x.RevenueId).Take(1).Select(y => y.Miktar).FirstOrDefault();




            return View();
        }
    }
}
