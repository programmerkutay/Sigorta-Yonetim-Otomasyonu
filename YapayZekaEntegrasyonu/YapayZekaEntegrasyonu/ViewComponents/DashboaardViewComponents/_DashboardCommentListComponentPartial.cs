using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardCommentListComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardCommentListComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var values = _context.Comments.Include(x=>x.AppUser).OrderByDescending(y=>y.CommentId).Take(15).ToList();
            return View(values);
        }
    }
}
