using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using Microsoft.EntityFrameworkCore;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogDetailViewComponents
{
    public class _BlogDetailCommentListComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogDetailCommentListComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke(int id)
        {
            var values = _context.Comments.Where(x => x.MakaleId == id && x.CommentStatus == "Yorum Onaylandı").Include(y=>y.AppUser).ToList();  
            return View(values);
        }
    }
}
