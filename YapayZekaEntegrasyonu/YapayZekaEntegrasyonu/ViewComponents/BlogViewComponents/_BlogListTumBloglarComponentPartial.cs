using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.BlogViewComponents
{
    public class _BlogListTumBloglarComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _BlogListTumBloglarComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            //var values = _context.Makalelers.Include(x=>x.Category).Include(y=>y.AppUser).ToList();

            var articles = _context.Makalelers
                                  .Include(x => x.Kategori)
                                  .Include(y => y.AppUser)
                                  .Include(z => z.Comments)
                                  .Select(a=>new ArticleListViewModel
                                  {
                                      ArticleId = a.MakaleId,
                                      Author = a.AppUser.Ad + " " + a.AppUser.Soyad,
                                      Kategori = a.Kategori.KategoriName,
                                      CreatedDate = a.OlusturmaTarihi,
                                      Icerik = a.Icerik,
                                      ImageUrl = a.KapakImageUrl,
                                      Title = a.Baslik,
                                      CommentCount = a.Comments.Count,
                                  })
                                  .ToList();

            return View(articles);
        }
    }
}
