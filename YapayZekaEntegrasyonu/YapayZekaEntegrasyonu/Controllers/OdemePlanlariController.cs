using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class OdemePlanlariController : Controller
    {
        private readonly AIContext _context;

        public OdemePlanlariController(AIContext context)
        {
            _context = context;
        }

        public IActionResult OdemePlanlariList()
        {
            ViewBag.ControllerName = "AI Destekli Sigorta Plani";
            ViewBag.PageName = "Mevcut Sigorta Planları";

            var values = _context.OdemePlanlaris.ToList();
            return View(values);
        }

        [HttpGet]
        public IActionResult YeniOdemePlanlari()
        {
            ViewBag.ControllerName = "AI Destekli Sigorta Plani";
            ViewBag.PageName = "Yeni Plan Oluşturma";

            return View();
        }

        [HttpPost]
        public IActionResult YeniOdemePlanlari(OdemePlanlari odemePlanlari)
        {
            _context.OdemePlanlaris.Add(odemePlanlari);
            _context.SaveChanges();
            return RedirectToAction("OdemePlanlariList");
        }

        [HttpGet]
        public IActionResult GuncelleOdemePlanlari(int id)
        {
            ViewBag.ControllerName = "AI Destekli Sigorta Plani";
            ViewBag.PageName = "Plan Güncelleme";

            var value = _context.OdemePlanlaris.Find(id);
            return View(value);
        }

        [HttpPost]
        public IActionResult GuncelleOdemePlanlari(OdemePlanlari odemePlanlari)
        {
            _context.OdemePlanlaris.Update(odemePlanlari);
            _context.SaveChanges();
            return RedirectToAction("OdemePlanlariList");
        }

        public IActionResult SilOdemePlanlari(int id)
        {
            var value = _context.OdemePlanlaris.Find(id);
            _context.OdemePlanlaris.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("OdemePlanlariList");
        }

        public IActionResult ChangeDurum(int id)
        {
            var value = _context.OdemePlanlaris.Find(id);
            if(value.OneCikan == true)
            {
                value.OneCikan=false;
            }
            else { value.OneCikan=true; }
            _context.SaveChanges();
            return RedirectToAction("OdemePlanlariList");
        }

        [HttpGet]
        public IActionResult CreateUserCustomezPlan()
        {
            ViewBag.ControllerName = "AI Destekli Sigorta Plani";
            ViewBag.PageName = "Müşteriye Özel AI Destekli Sigorta Planı Belirleme";

            var model = new YapayZekaIleRecommendationViewModel();
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUserCustomezPlan(YapayZekaIleRecommendationViewModel model)
        {
            if (model == null)
            {
                return Json(new { success = false, message = "Form verileri sunucuya ulaşamadı kral!" });
            }

            try
            {
                string hamApiKey = "";
                string apiKey = hamApiKey.Trim().Replace("\"", "").Replace("'", "");

                var userJson = JsonConvert.SerializeObject(model);

                var prompt = $@"
Sen profesyonel bir sigorta uzmanı AI asistanısın. 
Aşağıdaki kullanıcının bilgilerini analiz ederek en uygun sigorta paketini öner.

Paketler ve özellikleri:
1) Süper Paket (990 TL/ay): Yatarak tedavi, check-up, geniş yol yardım, yurtiçi seyahat güvencesi.
2) Standart Paket (790 TL/ay): Acil sağlık, müşteri hizmetleri, kaza sonrası tıbbi destek.
3) Ekonomik Paket (599 TL/ay): Temel sağlık, temel yol yardım.

Kullanıcı bilgileri:
{userJson}

Cevabını MUTLAKA sadece aşağıda verilen saf JSON şablonuna birebir uyacak şekilde döndür. Başka hiçbir metin veya açıklama ekleme!

JSON Şablonu:
{{
  ""RecommendedPackage"": ""Süper Paket | Standart Paket | Ekonomik Paket"",
  ""SecondBestPackage"": ""Süper Paket | Standart Paket | Ekonomik Paket"",
  ""AnalysisText"": ""Kullanıcının yaş, şehir, meslek ve sağlık durumuna özel detaylı risk analiz açıklaması.""
}}
";

                var httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var body = new
                {
                    model = "gpt-4o-mini",
                    messages = new[]
                    {
                        new { role = "user", content = prompt }
                    },
                    response_format = new { type = "json_object" }
                };

                var jsonBody = JsonConvert.SerializeObject(body);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync("https://api.openai.com/v1/chat/completions", content);

                if (!response.IsSuccessStatusCode)
                {
                    var errMessage = await response.Content.ReadAsStringAsync();
                    return Json(new { success = false, message = $"OpenAI Hatası: {response.StatusCode} - {errMessage}" });
                }

                var jsonResponse = await response.Content.ReadAsStringAsync();

                dynamic ai = JsonConvert.DeserializeObject(jsonResponse);
                string aiResult = ai.choices[0].message.content;

                dynamic result = JsonConvert.DeserializeObject(aiResult);

                if (result != null)
                {
                    model.RecommendedPackage = result?.RecommendedPackage ?? result?.recommendedPackage ?? result?.onerilenPaket ?? "Bilinmiyor";
                    model.SecondBestPackage = result?.SecondBestPackage ?? result?.secondBestPackage ?? result?.ikinciSecenek ?? "Bilinmiyor";
                    model.AnalysisText = result?.AnalysisText ?? result?.analysisText ?? result?.neden ?? "Analiz yapılamadı.";

                    model.onerilenPaket = model.RecommendedPackage;
                    model.ikinciSecenek = model.SecondBestPackage;
                    model.neden = model.AnalysisText;
                }

                return Json(new { success = true, data = model });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
    }
}