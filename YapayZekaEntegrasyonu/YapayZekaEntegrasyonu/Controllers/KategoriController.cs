using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class KategoriController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public KategoriController(AIContext context)
        {
            _context = context;
        }

        public IActionResult KategoriList()
        {
            ViewBag.ControllerName = "Kategoriler";
            ViewBag.PageName = "Kategori Listesi";
            var values= _context.Kategorilers.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniKategori()
        {
            return View();
        }
        [HttpPost]
        public IActionResult YeniKategori(Kategori kategori)
        {
            _context.Kategorilers.Add(kategori);
            _context.SaveChanges();
            return RedirectToAction("KategoriList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleKategori(int id)
        {
            var value = _context.Kategorilers.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleKategori(Kategori kategori)
        {
            _context.Kategorilers.Update(kategori);
            _context.SaveChanges();
            return RedirectToAction("KategoriList");
        }

        //silme-----------------------------
        
        public IActionResult SilKategori(int id)
        {
            var value = _context.Kategorilers.Find(id);
            _context.Kategorilers.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("KategoriList");
        }
        

    }
}
