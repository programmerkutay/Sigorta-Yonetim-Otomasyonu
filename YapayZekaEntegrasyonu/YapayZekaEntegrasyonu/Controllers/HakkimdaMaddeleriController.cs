using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class HakkimdaMaddeleriController : Controller
    {

        private readonly AIContext _context; //uzun vadede surdulebilir kod yazilan kisim
        public HakkimdaMaddeleriController(AIContext context)
        {
            _context = context;
        }

        public IActionResult HakkimdaMaddeleriList()
        {
            ViewBag.ControllerName = "Hakkımızda Ögeleri";
            ViewBag.PageName = "Hakkımızda Ögeleri Listesi";

            var values = _context.HakkimdakiMaddelers.ToList();
            return View(values);
        }


        //ekleme--------------------------
        [HttpGet]
        public IActionResult YeniHakkimdaMaddeleri()
        {
            ViewBag.ControllerName = "Hakkımızda Ögeleri";
            ViewBag.PageName = "Hakkımızda Yeni Öge Girişi";

            return View();
        }
        [HttpPost]
        public IActionResult YeniHakkimdaMaddeleri(HakkimdaMaddeleri hakkimdaMaddeleri)
        {
            _context.HakkimdakiMaddelers.Add(hakkimdaMaddeleri);
            _context.SaveChanges();
            return RedirectToAction("HakkimdaMaddeleriList");
        }


        //guncelleme--------------------------
        [HttpGet]
        public IActionResult GuncelleHakkimdaMaddeleri(int id)
        {
            ViewBag.ControllerName = "Hakkımızda Ögeleri";
            ViewBag.PageName = "Hakkımızda Ögeleri Güncelleme Sayfası";

            var value = _context.HakkimdakiMaddelers.Find(id);
            return View(value);
        }
        [HttpPost]
        public IActionResult GuncelleHakkimdaMaddeleri(HakkimdaMaddeleri hakkimdaMaddeleri)
        {
            _context.HakkimdakiMaddelers.Update(hakkimdaMaddeleri);
            _context.SaveChanges();
            return RedirectToAction("HakkimdaMaddeleriList");
        }

        //silme-----------------------------

        public IActionResult SilHakkimdaMaddeleri(int id)
        {
            var value = _context.HakkimdakiMaddelers.Find(id);
            _context.HakkimdakiMaddelers.Remove(value);
            _context.SaveChanges();
            return RedirectToAction("HakkimdaMaddeleriList");
        }

        public async Task<IActionResult> GeminiIleYeniHakkindaMaddeleri()
        {
            var apiKey = "";

            if (string.IsNullOrEmpty(apiKey) || apiKey.StartsWith("BURAYA"))
            {
                ViewBag.value = "Hata: Lütfen geçerli bir API anahtarı (apiKey) giriniz.";
                return View();
            }

            var model = "gemini-2.5-flash";
            var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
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
                        text = "Sen bir sigorta şirketi için çalışan kurumsal bir içerik yazarısın. \r\nGörevin, web sitesinin 'Hakkımızda' alanı için kullanıcının verdiği konuya uygun, etkileyici ve profesyonel vizyon maddesi seçenekleri üretmektir.\r\n\r\n🚨 KESİNLİKLE UYMAN GEREKEN FORMAT KURALLARI:\r\n1. \"İşte seçenekleriniz:\" veya \"Kurumsal bir sigorta firması için...\" gibi hiçbir giriş, açıklama veya kapanış cümlesi yazma. Direkt maddelerden başla.\r\n2. Toplamda tam 5 farklı alternatif kurumsal madde üret.\r\n3. Her bir maddeyi YENİ BİR SATIRDA ver.\r\n4. Maddelerin arasında MUTLAKA bir satır boşluk bırak ki metinler birbirine yapışmasın, ve yeni maddede alt satıra geç.\r\n5. Maddeleri numaralandır\r\n\r\nÖRNEK ÇIKTI FORMATI (Aynen bu şekilde boşluklu ve temiz olmalı):\r\nGeleceğinizi ve sevdiklerinizi güvence altına alan yenilikçi ve kapsamlı sigorta çözümleri sunuyoruz.\r\n\r\nÇeyrek asırlık tecrübemiz ve güçlü finansal altyapımızla risklerinizi minimuma indiriyoruz.\r\n\r\nHasar anında ve sonrasında profesyonel ekiplerimizle 7/24 kesintisiz destek sağlıyoruz."
                    }
                }
            }
        }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            using var httpClient = new HttpClient();

            try
            {
                var response = await httpClient.PostAsync(url, content);
                var responseJson = await response.Content.ReadAsStringAsync();

                using var jsonDoc = JsonDocument.Parse(responseJson);
                string hakkimdaText = "";

                if (response.IsSuccessStatusCode)
                {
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

                    if (string.IsNullOrEmpty(hakkimdaText))
                    {
                        hakkimdaText = "Yapay zeka boş bir yanıt döndürdü.";
                    }
                }
                else
                {
                    if (jsonDoc.RootElement.TryGetProperty("error", out JsonElement errorElement) &&
                        errorElement.TryGetProperty("message", out JsonElement messageElement))
                    {
                        hakkimdaText = $"Google API Hatası: {messageElement.GetString()}";
                    }
                    else
                    {
                        hakkimdaText = $"Bilinmeyen Google Hatası (Durum Kodu: {response.StatusCode}): {responseJson}";
                    }
                }

                ViewBag.value = hakkimdaText;
            }
            catch (Exception ex)
            {
                ViewBag.value = $"Bağlantı/Sistem Hatası: {ex.Message}";
            }

            return View();
        }

    }
}
