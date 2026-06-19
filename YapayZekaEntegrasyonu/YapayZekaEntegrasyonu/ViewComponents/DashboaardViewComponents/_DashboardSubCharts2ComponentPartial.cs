using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardSubCharts2ComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardSubCharts2ComponentPartial(AIContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var currentYear = DateTime.Now.Year;

            var monthlyData = await _context.Policies
                .Where(p => p.StartDate.Year == currentYear)
                .GroupBy(p => p.StartDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    TotalPremium = g.Sum(x => x.PremiumAmount)
                })
                .ToListAsync();

            // 12 aylık sabit array oluştu (boş aylar 0 görünsün diye)
            decimal[] revenues = new decimal[12];
            foreach (var item in monthlyData)
            {
                revenues[item.Month - 1] = item.TotalPremium;
            }

            ViewBag.MonthlyRevenues = revenues;

            return View();
        }
    }
}
