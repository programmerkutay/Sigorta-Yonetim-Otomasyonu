using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardPolicyTypesComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardPolicyTypesComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var result = _context.Policies
                                 .GroupBy(x => x.PolicyType)
                                 .Select(g => new PolicyGroupViewModel
                                 {
                                     PolicyType = g.Key,
                                     Count = g.Count()
                                 })
                                 .ToList();

            ViewBag.TotalPolicyCount = result.Sum(x => x.Count);

            return View(result);
        }
    }
}
