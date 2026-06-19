using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;

namespace YapayZekaEntegrasyonu.ViewComponents.DefaultViewComponents
{

    public class _DefaultOdemePlanComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DefaultOdemePlanComponentPartial(AIContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            //var values = _context.OdemePlanlaris.Where(x => x.OneCikan == true).ToList();

            var odemePlani1 = _context.OdemePlanlaris.Where(x => x.OneCikan == true).FirstOrDefault();
            ViewBag.odemePlani1Baslik = odemePlani1.Baslik;
            ViewBag.odemePlani1Odeme = odemePlani1.Odeme;
            ViewBag.odemePlani1Id = odemePlani1.OdemePlanlariId;

            var odemePlani2 = _context.OdemePlanlaris.Where(y => y.OneCikan == true).OrderByDescending(y => y.OdemePlanlariId).FirstOrDefault();
            ViewBag.odemePlani2Baslik = odemePlani2.Baslik;
            ViewBag.odemePlani2Odeme = odemePlani2.Odeme;
            ViewBag.odemePlani2Id = odemePlani2.OdemePlanlariId;

            var odemePlaniItem = _context.OdemePlanlariItems.Where(x => x.OdemePlanlariId == odemePlani1.OdemePlanlariId || x.OdemePlanlariId == odemePlani2.OdemePlanlariId).ToList();

            return View(odemePlaniItem);
        }
    }
}
