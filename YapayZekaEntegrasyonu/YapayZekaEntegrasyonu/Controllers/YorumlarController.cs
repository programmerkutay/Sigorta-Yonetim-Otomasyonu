using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class YorumlarController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public YorumlarController(AIContext context)
        {
            _context = context;
        }

        public IActionResult YorumlarList()
        {
            var values = _context.Yorumlars.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniYorumlar()
        {
            return View();
        }
        [HttpPost]
        public IActionResult YeniYorumlar(Yorumlar yorumlar)
        {
            _context.Yorumlars.Add(yorumlar);
            _context.SaveChanges();
            return RedirectToAction("YorumlarList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleYorumlar(int id)
        {
            var value = _context.Yorumlars.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleYorumlar(Yorumlar yorumlar)
        {
            _context.Yorumlars.Update(yorumlar);
            _context.SaveChanges();
            return RedirectToAction("YorumlarList");
        }

        //silme-----------------------------

        public IActionResult SilYorumlar(int id)
        {
            var value = _context.Yorumlars.Find(id);
            _context.Yorumlars.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("YorumlarList");
        }
        //---------------------------------------------------------------------
        // ai entegrasyonu


        [HttpGet]
        public async Task<IActionResult> AIileYeniYorum() // async asenkron metod, await ile beklenen islemler
        {
            string apiKey = "";

            string prompt = "Bir sigorta şirketi için gerçekçi müşteri deneyimlerine (testimonial) dair yorum oluştur. " +
                            "Toplamda tam olarak 6 tane müşteri yorumu istiyorum. Yanıtı SADECE ve SADECE aşağıda verdiğim JSON formatında dön, " +
                            "başka hiçbir açıklama, markdown işareti (```json gibi) veya giriş yazısı ekleme. " +
                            "Şema: [ { \"NameSurname\": \"Ad Soyad\", \"BasliklUnvan\": \"Müşteri Ünvanı\", \"YorumDetayi\": \"Yorum metni...\" } ]";

            using var client = new HttpClient(); // api istegi
            var model = "gemini-2.5-flash";
            var urlString = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var requestUri = new Uri(urlString, UriKind.Absolute);

            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json"); // apiye istek

            var response = await client.PostAsync(requestUri, jsonContent); // ai'ya istek gonderir

            if (!response.IsSuccessStatusCode)
            {
                return View("~/Views/Yorumlar/AIileYeniYorum.cshtml", new List<Yorumlar>());
            }

            var responseString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseString);

            var fullText = doc.RootElement.GetProperty("candidates")[0]
                                          .GetProperty("content")
                                          .GetProperty("parts")[0]
                                          .GetProperty("text")
                                          .GetString();

            fullText = fullText.Replace("```json", "").Replace("```", "").Trim();

            var resultList = JsonSerializer.Deserialize<List<Yorumlar>>(fullText);

            return View("~/Views/Yorumlar/AIileYeniYorum.cshtml", resultList);
        }
    }
}

