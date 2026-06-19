using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class AppUserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly AIContext _context;

        public AppUserController(AIContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult UserList()
        {
            var values = _userManager.Users.ToList();
            return View(values);
        }

        public async Task<IActionResult> AiIleUserProfile(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.name = user.Ad;
            ViewBag.surname = user.Soyad;
            ViewBag.Img = user.ImageUrl;
            ViewBag.aciklama = user.Aciklama;
            ViewBag.titleValue = user.Title;
            ViewBag.sehir = user.Sehir;
            ViewBag.education = user.Education;

            var articles = await _context.Makalelers
                                         .Where(x => x.AppUserId == id)
                                         .Select(y => y.Icerik)
                                         .ToListAsync();

            if (articles.Count == 0)
            {
                ViewBag.AIResult = "Bu kullanıcıya ait analiz yapılacak makale yok..!";
                return View(user);
            }

            var allArticles = string.Join("\n\n", articles);

            var apiKey = "";

            var prompt = $@"Sen bir sigorta sektöründe uzman içerik analistisin.
Elinde bir sigorta şirketinin çalışanının yazdığı tüm makaleler var.
Bu makaleler üzerinden çalışanın içerik üretim tarzını analiz et.
Analiz başlıkları:
1. Konu çeşitliliği ve odak alanları. (Sağlık, Kasko, Hayat, Tamamlayıcı, BES vb.)
2. Hedef kitle tahmini. (Bireysel/Kurumsal/Segment/Persona)
3. Dil ve anlatım tarzı (Tekniklik seviyesi, Okunabilirlik, İkna gücü.)
4. Sigorta terimlerini kullanma ve doğruluk düzeyi.
5. Müşteri ihtiyaçlarına ve risk yönetimimine odaklanma.
6. Pazarlama / Satış vurgusu, CTA netliği.
7. Geliştirilmesi gereken alanlar ve net aksiyon maddeleri.
Makaleler:
{allArticles}
Lütfen çıktıyı profesyonel rapor formatında, madde madde ve en sonda 5 maddelik aksiyon listesi ile ver ve tamamen Türkçe olsun.";

            var geminiRequestBody = new
            {
                contents = new object[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.3,
                    maxOutputTokens = 100 
                }
            };

            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(45); 

            
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={apiKey}";
            var json = JsonSerializer.Serialize(geminiRequestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var httpResponse = await client.PostAsync(url, content);
                var respText = await httpResponse.Content.ReadAsStringAsync();

                if (!httpResponse.IsSuccessStatusCode)
                {
                    ViewBag.AIResult = "Google AI Studio Hatası: " + httpResponse.StatusCode + " - " + respText;
                    return View(user);
                }

                using var doc = JsonDocument.Parse(respText);
                var aiText = doc.RootElement
                                .GetProperty("candidates")[0]
                                .GetProperty("content")
                                .GetProperty("parts")[0]
                                .GetProperty("text")
                                .GetString();

                ViewBag.AIResult = aiText ?? "Google boş yanıt döndü.";
            }
            catch (Exception ex)
            {
                ViewBag.AIResult = "Dönüşüm veya Ağ Hatası: " + ex.Message;
            }

            return View(user);
        }

        public async Task<IActionResult> AiIleUserCommentsProfile(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            ViewBag.name = user.Ad;
            ViewBag.surname = user.Soyad;
            ViewBag.Img = user.ImageUrl;
            ViewBag.aciklama = user.Aciklama;
            ViewBag.titleValue = user.Title;
            ViewBag.sehir = user.Sehir;
            ViewBag.education = user.Education;

            var comments = await _context.Comments
                                         .Where(x => x.AppUserId == id)
                                         .Select(y => y.CommentDetail)
                                         .ToListAsync();

            if (comments.Count == 0)
            {
                ViewBag.AIResult = "Bu kullanıcıya ait analiz yapılacak yorum bulunamadı..!";
                return View(user);
            }

            var allComments = string.Join("\n\n", comments);

            var apiKey = "";

            var prompt = $@"Sen kullanıcı davranış analizi yapan uzman bir yapay zekasın.
Aşağıdaki yorumlara göre kullanıcıyı değerlendir.
Analiz başlıkları:
1. Genel duygu durumu.(pozitif, negatif, notr)
2. Toksik içerik var mı?(örnekleriyle)
3. İlgi alanları / konu başlıkları.
4. İletişim tarzı.
5. Geliştirmesi gereken iletişim alanları.

Yorumlar:
{allComments}
Lütfen çıktıyı profesyonel rapor formatında, 5 madde kısa özetle ver ve tamamen Türkçe olsun.";

            var geminiRequestBody = new
            {
                contents = new object[]
                {
                    new
                    {
                        parts = new object[]
                        {
                            new { text = prompt }
                        }
                    }
                },
                generationConfig = new
                {
                    temperature = 0.3,
                    maxOutputTokens = 100 
                }
            };

            using var client = new HttpClient();
            client.Timeout = TimeSpan.FromSeconds(45); 

            var url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent?key={apiKey}";
            var json = JsonSerializer.Serialize(geminiRequestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var httpResponse = await client.PostAsync(url, content);
                var respText = await httpResponse.Content.ReadAsStringAsync();

                if (!httpResponse.IsSuccessStatusCode)
                {
                    ViewBag.AIResult = "Google AI Studio Hatası: " + httpResponse.StatusCode + " - " + respText;
                    return View(user);
                }

                using var doc = JsonDocument.Parse(respText);
                var aiText = doc.RootElement
                                .GetProperty("candidates")[0]
                                .GetProperty("content")
                                .GetProperty("parts")[0]
                                .GetProperty("text")
                                .GetString();

                ViewBag.AIResult = aiText ?? "Google boş yanıt döndü.";
            }
            catch (Exception ex)
            {
                ViewBag.AIResult = "Dönüşüm veya Ağ Hatası: " + ex.Message;
            }

            return View(user);
        }
    }
}