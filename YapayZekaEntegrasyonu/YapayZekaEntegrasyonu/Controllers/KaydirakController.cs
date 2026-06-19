using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class KaydirakController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public KaydirakController(AIContext context)
        {
            _context = context;
        }

        public IActionResult KaydirakList()
        {
            var values = _context.Kaydiraks.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniKaydirak()
        {
            return View();
        }
        [HttpPost]
        public IActionResult YeniKaydirak(Kaydirak kaydirak)
        {
            _context.Kaydiraks.Add(kaydirak);
            _context.SaveChanges();
            return RedirectToAction("KaydirakList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleKaydirak(int id)
        {
            var value = _context.Kaydiraks.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleKaydirak(Kaydirak kaydirak)
        {
            _context.Kaydiraks.Update(kaydirak);
            _context.SaveChanges();
            return RedirectToAction("KaydirakList");
        }

        //silme-----------------------------

        public IActionResult SilKaydirak(int id)
        {
            var value = _context.Kaydiraks.Find(id);
            _context.Kaydiraks.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("KaydirakList");
        }
    }
}
