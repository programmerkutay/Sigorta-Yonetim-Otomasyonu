using Microsoft.AspNetCore.Mvc;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;
using YapayZekaEntegrasyonu.Services;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class MesajController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        private readonly AIService _aiService;

        public MesajController(AIContext context, AIService aiService)
        {
            _context = context;
            _aiService = aiService;
        }

        public IActionResult MesajList()
        {
            ViewBag.ControllerName = "Mesajlar";
            ViewBag.PageName = "İletişim Panelinden Gelen Mesajlar";

            var values = _context.Mesajlars.ToList();
            return View(values);
        }

        [HttpPost]
        public IActionResult DurumDegistir(int id)
        {
            var value = _context.Mesajlars.FirstOrDefault(x => x.MesajId == id);

            if (value != null)
            {
                value.OkunduBilgisi = !value.OkunduBilgisi;

                _context.Entry(value).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

                _context.SaveChanges();

                return Json(new { success = true, isRead = value.OkunduBilgisi });
            }

            return Json(new { success = false });
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniMesaj()
        {
            return View();
        }

        [HttpPost]
        [IgnoreAntiforgeryToken]
        public async Task<IActionResult> YeniMesaj([FromForm] Mesaj mesaj)
        {
            if (mesaj == null || string.IsNullOrEmpty(mesaj.MesajDetay))
            {
                return BadRequest("Form verileri controller'a boş ulaştı!");
            }

            try
            {
                var combinedText = $"{mesaj.Konu} {mesaj.MesajDetay}";

                var predictedCategory = await _aiService.PredictCategoryAsync(combinedText);
                var Oncelik = await _aiService.PredictPriorityAsync(combinedText);

                mesaj.OncelikPriority = Oncelik;
                mesaj.AiKategori = predictedCategory;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== YAPAY ZEKA HATASI ===: {ex.Message}");

                mesaj.AiKategori = "Hata Oluştu";
                mesaj.OncelikPriority = "Hata-Low";
            }

            mesaj.OkunduBilgisi = false;
            mesaj.GonderiTarihi = DateTime.Now;

            _context.Mesajlars.Add(mesaj);
            _context.SaveChanges();

            return RedirectToAction("MesajList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleMesaj(int id)
        {
            var value = _context.Mesajlars.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleMesaj(Mesaj mesaj)
        {
            _context.Mesajlars.Update(mesaj);
            _context.SaveChanges();
            return RedirectToAction("MesajList");
        }

        //silme-----------------------------
        public IActionResult SilMesaj(int id)
        {
            var value = _context.Mesajlars.Find(id);
            _context.Mesajlars.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("MesajList");
        }
    }
}