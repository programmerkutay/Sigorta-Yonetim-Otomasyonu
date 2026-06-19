using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class MakaleController : Controller
    {
        private readonly AIContext _context; // Uzun vadede sürdürülebilir kod yazılan kısım

        public MakaleController(AIContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("Makale/MakaleList")]
        public IActionResult MakaleList()
        {
            ViewBag.ControllerName = "Makaleler";
            ViewBag.PageName = "Makale Listesi";

            var values = _context.Makalelers
                                 .Include(x => x.AppUser)
                                 .Include(x => x.Kategori)
                                 .ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult YeniMakale()
        {
            ViewBag.ControllerName = "Makaleler";
            ViewBag.PageName = "Yeni Makale Oluştur";

            ViewBag.Kategoriler = _context.Kategorilers
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.KategoriId.ToString(),
                    Text = x.KategoriName
                }).ToList();

            ViewBag.Yazarlar = _context.Users
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.Id,
                    Text = x.Ad + " " + x.Soyad
                }).ToList();

            return View();
        }

        [HttpPost]
        public IActionResult YeniMakale(Makale makale)
        {
            makale.OlusturmaTarihi = DateTime.Now;

            makale.Status ??= "Onay Bekliyor";
            makale.Period ??= "Standart Yayın";

            _context.Makalelers.Add(makale);
            _context.SaveChanges();
            return RedirectToAction("MakaleList");
        }

        [HttpGet]
        public IActionResult GuncelleMakale(int id)
        {
            ViewBag.ControllerName = "Makaleler";
            ViewBag.PageName = "Makale Güncelleme Sayfası";

            ViewBag.Kategoriler = _context.Kategorilers
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.KategoriId.ToString(),
                    Text = x.KategoriName
                }).ToList();

            ViewBag.Yazarlar = _context.Users
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.Id,
                    Text = x.Ad + " " + x.Soyad
                }).ToList();

            var value = _context.Makalelers.Find(id);
            if (value == null)
            {
                return RedirectToAction("MakaleList");
            }
            return View(value);
        }

        [HttpPost]
        public IActionResult GuncelleMakale(Makale makale)
        {
            var existingMakale = _context.Makalelers.Find(makale.MakaleId);

            if (existingMakale != null)
            {
                existingMakale.Baslik = makale.Baslik;
                existingMakale.Icerik = makale.Icerik;
                existingMakale.KategoriId = makale.KategoriId;
                existingMakale.KapakImageUrl = makale.KapakImageUrl;
                existingMakale.AnaKapakImageUrl = makale.AnaKapakImageUrl;

                existingMakale.Status = makale.Status ?? "Onay Bekliyor";
                existingMakale.Period = makale.Period ?? "Standart Yayın";

                if (!string.IsNullOrEmpty(makale.AppUserId))
                {
                    existingMakale.AppUserId = makale.AppUserId;
                }

                if (makale.OlusturmaTarihi != DateTime.MinValue)
                {
                    existingMakale.OlusturmaTarihi = makale.OlusturmaTarihi;
                }

                _context.SaveChanges();
            }

            return RedirectToAction("MakaleList");
        }

        public IActionResult SilMakale(int id)
        {
            var value = _context.Makalelers.Find(id);
            if (value != null)
            {
                _context.Makalelers.Remove(value);
                _context.SaveChanges();
            }
            return RedirectToAction("MakaleList");
        }

        [HttpGet]
        public IActionResult OpenAiIleYeniMakale()
        {
            ViewBag.ControllerName = "Makaleler";
            ViewBag.PageName = "Yapay Zeka İle Makale Oluştur";

            ViewBag.Kategoriler = _context.Kategorilers
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.KategoriId.ToString(),
                    Text = x.KategoriName
                }).ToList();

            ViewBag.Yazarlar = _context.Users
                .Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem
                {
                    Value = x.Id,
                    Text = x.Ad + " " + x.Soyad
                }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> OpenAiIleYeniMakale(string promt, int KategoriId, string Status, string Period, string Baslik, string AppUserId)
        {
            ViewBag.Kategoriler = _context.Kategorilers.Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = x.KategoriId.ToString(), Text = x.KategoriName }).ToList();
            ViewBag.Yazarlar = _context.Users.Select(x => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem { Value = x.Id, Text = x.Ad + " " + x.Soyad }).ToList();

            ViewBag.ControllerName = "Makaleler";
            ViewBag.PageName = "Yapay Zeka İle Makale Oluştur";

            var apiKey = ""; 

            if (string.IsNullOrEmpty(promt) || string.IsNullOrEmpty(Baslik) || KategoriId == 0 || string.IsNullOrEmpty(AppUserId))
            {
                ViewBag.makale = "Lütfen Başlık, Yazar, Kategori ve Yapay Zeka için bir özet girin cano.";
                return View();
            }

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

            var requestData = new
            {
                model = "gpt-3.5-turbo",
                messages = new[]
                {
                    new { role = "system", content = "Sen bir sigorta şirketi için çalışan, içerik yazarlığı yapan bir yapay zekasın. Kullanıcının verdiği özet and anahtar kelimelere göre, sigortacılık sektörüyle ilgili makale üret. HTML formatında başlıklar (<h2>, <h3>) ve paragraflar (<p>) kullanarak temiz bir içerik üret. En az 1000 karakter olsun." },
                    new { role = "user", content = promt }
                },
                temperature = 0.7
            };

            var response = await client.PostAsJsonAsync("https://api.openai.com/v1/chat/completions", requestData);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OpenAIResponse>();
                var content = result?.choices?[0]?.message?.content;

                if (!string.IsNullOrEmpty(content))
                {
                    var yeniMakale = new Makale
                    {
                        Baslik = Baslik,
                        Icerik = content,
                        OlusturmaTarihi = DateTime.Now,
                        KategoriId = KategoriId,
                        Status = Status ?? "Onay Bekliyor",
                        Period = Period ?? "Standart Yayın",
                        KapakImageUrl = "/images/ai_default.jpg",
                        AnaKapakImageUrl = "/images/ai_default_main.jpg",
                        AppUserId = AppUserId 
                    };

                    _context.Makalelers.Add(yeniMakale);
                    _context.SaveChanges();

                    ViewBag.makale = content;
                    ViewBag.Mesaj = "Yapay zeka makaleyi aslanlar gibi üretti ve seçtiğin yazara tanımlayarak kaydetti! __ :)";
                }
                else
                {
                    ViewBag.makale = "Yapay zekadan boş içerik döndü.";
                }
            }
            else
            {
                ViewBag.makale = "Bakiye Olmadığı veya İstek Hatalı Olduğu İçin Bir Hata Oluştu/ " + response.StatusCode;
            }

            return View();
        }

        public class OpenAIResponse
        {
            public List<Choice> choices { get; set; }
        }

        public class Choice
        {
            public Message message { get; set; }
        }

        public class Message
        {
            public string role { get; set; }
            public string content { get; set; }
        }
    }
}