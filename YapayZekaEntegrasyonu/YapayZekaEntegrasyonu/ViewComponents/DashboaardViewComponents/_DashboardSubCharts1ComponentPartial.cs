using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardSubCharts1ComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardSubCharts1ComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var policiyData = _context.Policies
                .GroupBy(p => p.PolicyType)
                .Select(g => new
                {
                    PolicyType = g.Key,
                    Count = g.Count()
                }).ToList();

            ViewBag.policyData = JsonConvert.SerializeObject(policiyData);

            return View();
        }
    }
}
