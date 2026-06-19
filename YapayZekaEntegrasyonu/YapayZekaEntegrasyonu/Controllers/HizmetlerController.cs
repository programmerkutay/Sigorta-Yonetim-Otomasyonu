using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class HizmetlerController : Controller
    {

        private readonly AIContext _context;
        public HizmetlerController(AIContext context)
        {
            _context = context;
        }

        public IActionResult HizmetlerList()
        {
            var values = _context.Hizmetlers.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniHizmetler()
        {
            return View();
        }
        [HttpPost]
        public IActionResult YeniHizmetler(Hizmetler hizmetler)
        {
            _context.Hizmetlers.Add(hizmetler);
            _context.SaveChanges();
            return RedirectToAction("HizmetlerList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleHizmetler(int id)
        {
            var value = _context.Hizmetlers.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleHizmetler(Hizmetler hizmetler)
        {
            _context.Hizmetlers.Update(hizmetler);
            _context.SaveChanges();
            return RedirectToAction("HizmetlerList");
        }

        //silme-----------------------------

        public IActionResult SilHizmetler(int id)
        {
            var value = _context.Hizmetlers.Find(id);
            _context.Hizmetlers.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("HizmetlerList");
        }

        public async Task<IActionResult> AnthropicIleYeniHizmetler()
        {
            string apiKey = "";
            string prompt = "Sigorta şirketi için hizmetler bölümü hazırla. 5 farklı hizmet olmalı. Maksimum 60-70 karakterden oluşan 5 tane hizmet içeriği yaz.";

            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://api.anthropic.com/");
            client.DefaultRequestHeaders.Add("x-api-key", apiKey);
            client.DefaultRequestHeaders.Add("anthropic-version","2026-01-01");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var requestBody = new
            {
                model = "claude-3-opus-20240229",
                max_tokens = 512,
                temperature = 0.5,
                mesajs = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                }
            };
            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody));
            var response = await client.PostAsync("v1/messages" , jsonContent);

            if(!response.IsSuccessStatusCode)
            {
                ViewBag.services = new List<string>
                {
                    $"Claude Api'den Cevap Alınamadı. HATA: {response.StatusCode}"
                };
                return View();
            }
            else
            {
                var responseString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(responseString);

                var fullText=doc.RootElement
                                 .GetProperty("content")[0]
                                 .GetProperty("text")
                                 .GetString();  
                var services=fullText.Split('\n')
                                     .Where(x =>!string.IsNullOrEmpty(x))
                                     .Select(x=>x.TrimStart('1','2','3','4','5','.',' '))
                                     .ToList();
                ViewBag.services = services;

            }

            return View();
        }
    }
}
