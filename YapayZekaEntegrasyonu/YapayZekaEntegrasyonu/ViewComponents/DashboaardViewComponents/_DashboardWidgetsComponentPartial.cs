using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardWidgetsComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardWidgetsComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            int r1, r2, r3, r4;
            int n1, n2, n3, n4;
            Random random = new Random();

            r1 = random.Next(0, 10);
            n1 = random.Next(1, 30);

            r2 = random.Next(0, 10);
            n2 = random.Next(1, 30);

            r3 = random.Next(0, 10);
            n3 = random.Next(1, 30);

            r4 = random.Next(0, 10);
            n4 = random.Next(1, 30);


            ViewBag.v1 = _context.Makalelers.Count();
            ViewBag.v2 = _context.Kategorilers.Count();
            ViewBag.v3 = _context.Comments.Count();
            ViewBag.v4 = _context.Users.Count();


            ViewBag.r1 = n1 + "." + r1;
            ViewBag.r1 = n2 + "." + r2;
            ViewBag.r1 = n3 + "." + r3;
            ViewBag.r1 = n4 + "." + r4;


            return View();
        }

    }
}
