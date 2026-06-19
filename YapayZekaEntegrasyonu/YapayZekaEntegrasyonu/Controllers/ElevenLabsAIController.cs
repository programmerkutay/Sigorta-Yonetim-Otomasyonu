using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;
using System.Text.Json;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic; 
namespace YapayZekaEntegrasyonu.Controllers
{
    public class ElevenLabsAIController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string FolderName = "voices";
        private const string DefaultVoiceId = "EXAVITQu4vr4xnSDxMaL";
        private const string ModelId = "eleven_multilingual_v2";

        public ElevenLabsAIController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        #region Sistem Destek ve Navigasyon Lojistiği
        private void SetPageNavigation(string pageName)
        {
            ViewBag.ControllerName = "Sesli Yanıt AI";
            ViewBag.PageName = pageName;
        }
        private void LoadPastAudioFiles()
        {
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName);
            if (Directory.Exists(folderPath))
            {
                var directory = new DirectoryInfo(folderPath);

                var files = directory.GetFiles("*.mp3")
                                     .OrderByDescending(f => f.CreationTime)
                                     .Select(f => $"/{FolderName}/{f.Name}")
                                     .ToList();

                ViewBag.PastAudios = files;
            }
            else
            {
                ViewBag.PastAudios = new List<string>();
            }
        }
        #endregion

        #region Dinamik Dosya Yönetimi (AJAX Endpoint)
        [HttpPost]
        public IActionResult DeleteAudioFile(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
            {
                return Json(new { success = false, message = "Geçersiz dosya yolu." });
            }

            try
            {
                if (!fileUrl.StartsWith("/voices/"))
                {
                    return Json(new { success = false, message = "Yetkisiz dizin erişimi engellendi." });
                }

                string fileName = Path.GetFileName(fileUrl);
                string absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "voices", fileName);

                if (System.IO.File.Exists(absolutePath))
                {
                    System.IO.File.Delete(absolutePath);
                    return Json(new { success = true, message = "Ses dosyası sunucudan başarıyla kaldırıldı." });
                }

                return Json(new { success = false, message = "Dosya sunucuda bulunamadı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Silme işlemi sırasında hata oluştu: {ex.Message}" });
            }
        }
        #endregion

        #region Metin Giriş Stüdyosu (Text To Speech)
        [HttpGet]
        public IActionResult SpeakSigortaAnswer()
        {
            SetPageNavigation("Sesli Asistan Stüdyosu");
            LoadPastAudioFiles();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SpeakSigortaAnswer(string text)
        {
            SetPageNavigation("Sesli Asistan Stüdyosu");

            if (string.IsNullOrWhiteSpace(text))
            {
                ViewBag.Error = "Lütfen seslendirilecek geçerli bir metin giriniz.";
                LoadPastAudioFiles();
                return View();
            }

            string audioUrl = await GenerateAudioFromElevenLabs(text);

            if (string.IsNullOrEmpty(audioUrl))
            {
                ViewBag.Error = "Ses sentezleme işlemi sırasında bir hata oluştu. Lütfen parametreleri kontrol ediniz.";
                LoadPastAudioFiles();
                return View();
            }

            ViewBag.AudioUrl = audioUrl;
            LoadPastAudioFiles();
            return View();
        }
        #endregion

        #region Akıllı Sohbet & Sesli Yanıt Paneli (Chat Bot)
        [HttpGet]
        public IActionResult SpeakSigortaAnswer3()
        {
            SetPageNavigation("Akıllı Sohbet & Sesli Yanıt");
            return View();
        }

        [HttpPost]
        public IActionResult GetChatResponse(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Json(new { success = false, message = "Geçersiz metin." });
            }

            string aiTextResponse = $"Sigorta talebiniz incelenmiştir. Belirttiğiniz '{text}' konusu hakkında müşteri temsilcimiz en kısa sürede sizinle iletişime geçecektir.";

            return Json(new { success = true, answer = aiTextResponse });
        }

        [HttpPost]
        public async Task<IActionResult> StreamChatAudio(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return Json(new { success = false, message = "Seslendirilecek metin bulunamadı." });
            }

            string audioUrl = await GenerateAudioFromElevenLabs(text);

            if (string.IsNullOrEmpty(audioUrl))
            {
                return Json(new { success = false, message = "Ses sentezlenemedi." });
            }

            return Json(new { success = true, audioUrl = audioUrl });
        }
        #endregion

        #region Merkezi ElevenLabs API Lojistik Motoru
        private async Task<string> GenerateAudioFromElevenLabs(string text)
        {
            string apiKey = ""; 
            string url = $"https://api.elevenlabs.io/v1/text-to-speech/{DefaultVoiceId}/stream";

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("xi-api-key", apiKey);

                var requestBody = new
                {
                    text = text,
                    model_id = ModelId,
                    voice_settings = new { stability = 0.5, similarity_boost = 0.8 }
                };

                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                string json = JsonSerializer.Serialize(requestBody, options);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, content);

                if (!response.IsSuccessStatusCode) return string.Empty;

                var audioBytes = await response.Content.ReadAsByteArrayAsync();

                string fileName = $"voice_{Guid.NewGuid()}.mp3";
                string relativePath = Path.Combine("/", FolderName, fileName).Replace("\\", "/");
                string absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", FolderName, fileName);

                string directoryPath = Path.GetDirectoryName(absolutePath)!;
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                await System.IO.File.WriteAllBytesAsync(absolutePath, audioBytes);

                return relativePath;
            }
            catch
            {
                return string.Empty;
            }
        }
        #endregion
    }
}