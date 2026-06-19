using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class HakkindaController : Controller
    {
        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public HakkindaController(AIContext context)
        {
            _context = context;
        }

        public IActionResult HakkindaList()
        {
            ViewBag.ControllerName = "Hakkımızda";
            ViewBag.PageName = "Hakkımızda Listesi";

            var values= _context.Hakkimdakilers.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniHakkinda()
        {
            ViewBag.ControllerName = "Hakkımızda";
            ViewBag.PageName = "Hakkımızda Yeni Yazı Girişi";
            return View();
        }
        [HttpPost]
        public IActionResult YeniHakkinda(Hakkinda hakkinda)
        {
            _context.Hakkimdakilers.Add(hakkinda);
            _context.SaveChanges();
            return RedirectToAction("HakkindaList");
        }

        //silme-----------------------------
        public IActionResult SilHakkinda(int id)
        {
            var value = _context.Hakkimdakilers.Find(id);
            _context.Hakkimdakilers.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("HakkindaList");
        }

        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleHakkinda(int id)
        {
            ViewBag.ControllerName = "Hakkımızda";
            ViewBag.PageName = "Hakkımızda Yazı Güncelleme Sayfası";
            var value = _context.Hakkimdakilers.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleHakkinda(Hakkinda hakkinda)
        {
            _context.Hakkimdakilers.Update(hakkinda);
            _context.SaveChanges();
            return RedirectToAction("HakkindaList");
        }

        [HttpGet]
        public async Task<IActionResult> GeminiIleYeniHakkinda()
        {
            var apiKey = "";
            var model = "gemini-3.5-flash";
            var url = $"https://generativelanguage.googleapis.com/v1/models/{model}:generateContent?key={apiKey}";
            var requestBody = new
            {
                contents = new[]
                {
                    new
                    {
                        parts = new[]
                        {
                            new
                            {
                                text="Kurumsal bir sigorta firması için etkileyici, güven verici ve profesyonel bir 'Hakkımızda' yazısı oluştur."
                            }
                        }
                    }
                }
            };

            //var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            //using var httpClient = new HttpClient();
            //var response = await httpClient.PostAsync(url, content);
            //var responseJson=await response.Content.ReadAsStringAsync();

            //using var jsonDoc = JsonDocument.Parse(responseJson);
            //var hakkimdaText=jsonDoc.RootElement
            //.GetProperty("candidates")[0]
            //.GetProperty("content")
            //.GetProperty("parts")[0]
            //.GetProperty("text")
            //.GetString();
            //ViewBag.value = hakkimdaText;
            //
            //return View();

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            using var httpClient = new HttpClient();
            var response = await httpClient.PostAsync(url, content);
            var responseJson = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(responseJson);
            
            string hakkimdaText = "Bir hata oluştu veya yapay zeka yanıt veremedi.";

            if (jsonDoc.RootElement.TryGetProperty("candidates", out JsonElement candidates) && candidates.GetArrayLength() > 0)
            {
                var firstCandidate = candidates[0];

                if (firstCandidate.TryGetProperty("content", out JsonElement contentElement))
                {
                    if (contentElement.TryGetProperty("parts", out JsonElement parts) && parts.GetArrayLength() > 0)
                    {
                        var firstPart = parts[0];

                        if (firstPart.TryGetProperty("text", out JsonElement textElement))
                        {
                            hakkimdaText = textElement.GetString();
                        }
                    }
                }
            }
            else
            {
                // System.Diagnostics.Debug.WriteLine("API'den gelen beklenmeyen JSON: " + responseJson);
            }

            ViewBag.value = hakkimdaText;

            return View();
        }
    }
}




