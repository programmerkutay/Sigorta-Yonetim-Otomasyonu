using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class TanitimVideosuController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public TanitimVideosuController(AIContext context)
        {
            _context = context;
        }

        public IActionResult TanitimVideosuList()
        {
            var values = _context.TanitimVideos.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniTanitimVideosu()
        {
            return View();
        }
        [HttpPost]
        public IActionResult YeniTanitimVideosu(TanitimVideosu tanitimVideosu)
        {
            _context.TanitimVideos.Add(tanitimVideosu);
            _context.SaveChanges();
            return RedirectToAction("TanitimVideosuList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleTanitimVideosu(int id)
        {
            var value = _context.TanitimVideos.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleTanitimVideosu(TanitimVideosu tanitimVideosu)
        {
            _context.TanitimVideos.Update(tanitimVideosu);
            _context.SaveChanges();
            return RedirectToAction("TanitimVideosuList");
        }

        //silme-----------------------------

        public IActionResult SilTanitimVideosu(int id)
        {
            var value = _context.TanitimVideos.Find(id);
            _context.TanitimVideos.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("TanitimVideosuList");
        }
    }
}
