using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class CommentController : Controller
    {
        private readonly AIContext _context;

        public CommentController(AIContext context)
        {
            _context = context;
        }

        public IActionResult CommentList()
        {
            var values = _context.Comments.Include(x => x.AppUser).Include(y => y.Makale).ToList();
            return View(values);
        }
    }
}
