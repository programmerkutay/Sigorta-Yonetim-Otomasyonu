using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardAppUserHizliViewComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardAppUserHizliViewComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Users
                                 .GroupJoin(
                                 _context.Policies,
                                 user => user.Id,
                                 policy => policy.AppUserId,
                                 (user, policies) => new UserPolicySummaryViewModel
                                 {
                                     ImageUrl = user.ImageUrl,
                                     UserId = user.Id,
                                     FullName = user.Ad + " " + user.Soyad,
                                     PolicyCount = policies.Count(),
                                     TotalPremium = policies.Sum(p => (decimal?)p.PremiumAmount) ?? 0
                                 })
                                 .OrderByDescending(x => x.PolicyCount)
                                 .ToList();


            return View(values);
        }

    }
}
