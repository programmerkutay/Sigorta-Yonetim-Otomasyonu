using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class IletisimBilgileriController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public IletisimBilgileriController(AIContext context)
        {
            _context = context;
        }

        public IActionResult IletisimBilgileriList()
        {
            ViewBag.ControllerName = "İletişim Bilgileri";
            ViewBag.PageName = "İletişim Bilgileri Listesi";

            var values = _context.IletisimBilgileris.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniIletisimBilgileri()
        {
            ViewBag.ControllerName = "İletişim Bilgileri";
            ViewBag.PageName = "Yeni İletişim Bilgisi Ekleme";

            return View();
        }

        [HttpPost]
        public IActionResult YeniIletisimBilgileri(IletisimBilgileri iletisimBilgileri)
        {
            _context.IletisimBilgileris.Add(iletisimBilgileri);
            _context.SaveChanges();
            return RedirectToAction("IletisimBilgileriList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleIletisimBilgileri(int id)
        {
            ViewBag.ControllerName = "İletişim Bilgileri";
            ViewBag.PageName = "İletişim Bilgisi Güncelleme";

            var value = _context.IletisimBilgileris.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult GuncelleIletisimBilgileri(IletisimBilgileri iletisimBilgileri)
        {
            _context.IletisimBilgileris.Update(iletisimBilgileri);
            _context.SaveChanges();
            return RedirectToAction("IletisimBilgileriList");
        }

        //silme-----------------------------

        public IActionResult SilIletisimBilgileri(int id)
        {
            var value = _context.IletisimBilgileris.Find(id);
            _context.IletisimBilgileris.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("IletisimBilgileriList");
        }


    }
}

