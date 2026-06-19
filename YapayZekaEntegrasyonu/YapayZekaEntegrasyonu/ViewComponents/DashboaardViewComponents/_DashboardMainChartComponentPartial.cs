using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardMainChartComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardMainChartComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var revenueData = _context.Revenues
                              .GroupBy(r => r.ProcessDate.Month)
                              .Select(g => new { Month = g.Key, TotalAmount = g.Sum(x => x.Miktar) })
                              .ToList();

            var expenseData = _context.Expenses
                              .GroupBy(e => e.ExpenseDate.Month)
                              .Select(g => new { Month = g.Key, TotalAmount = g.Sum(x => x.Miktar) })
                              .ToList();

            var fixed12Months = Enumerable.Range(1, 12).ToList();

            var model = new RevenueExpenseChartViewModel()
            {
                Aylars = fixed12Months.Select(x => new System.Globalization.CultureInfo("tr-TR").DateTimeFormat.GetAbbreviatedMonthName(x)).ToList(),

                revenueTotals = fixed12Months.Select(m => revenueData.FirstOrDefault(x => x.Month == m)?.TotalAmount ?? 0).ToList(),
                expenseTotals = fixed12Months.Select(m => expenseData.FirstOrDefault(x => x.Month == m)?.TotalAmount ?? 0).ToList()
            };

            ViewBag.v1 = _context.Revenues.Any() ? _context.Revenues.Sum(x => x.Miktar) : 0;
            ViewBag.v2 = _context.Expenses.Any() ? _context.Expenses.Sum(x => x.Miktar) : 0;

            return View(model);
        }
    }
}
