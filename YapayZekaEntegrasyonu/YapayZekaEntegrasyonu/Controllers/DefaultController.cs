using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Entities;

namespace YapayZekaEntegrasyonu.Controllers
{
    public class DefaultController : Controller
    {
        private readonly AIContext _context;

        public DefaultController(AIContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public PartialViewResult MesajGonder()
        {
            return PartialView();
        }

        [HttpPost]
        public async Task<IActionResult> MesajGonder(Mesaj mesaj)
        {
            mesaj.GonderiTarihi = DateTime.Now;
            mesaj.OkunduBilgisi = false;

            _context.Mesajlars.Add(mesaj);
            _context.SaveChanges();

            #region openAi_analiz

            string apiKey = "";

            string prompt = "Sen, dinamik ve güvenilir bir sigorta şirketinin müşteri ilişkileri yönetimi için özel olarak eğitilmiş, yapay zeka tabanlı kıdemli bir kurumsal asistansın. Web sitemizdeki iletişim formu üzerinden müşterilerimizden gelen mesajı samimi, kurumsal, net ve çözüm odaklı bir dille yanıtla.\n\n" +
                            "Kuralların:\n" +
                            "1. Mesaja her zaman 'Merhaba [Kullanıcı Adı] Bey/Hanım,' diyerek başla.\n" +
                            "2. Çok soğuk ve robotik olma. Güven veren, empati kurabilen, kurumsal samimi bir üslup kullan. Yanıtlarını 2-3 paragrafla sınırla.\n" +
                            "3. Eksik bilgi varsa kibarca talep et. Fiyat, ödeme gibi konularda kesin rakam verme, müşteri temsilcisine yönlendir.\n" +
                            "4. 'Talebiniz sistemimize başarıyla kaydedilmiştir. Temsilcilerimiz en kısa sürede sizinle iletişime geçecektir.' bilgisini ver.\n" +
                            "5. Kurumsal bir iyi dilekle maili bitir. Ekstra açıklama ekleme, sadece mail gövdesini oluştur.\n\n" +
                            $"Müşterinin Adı: {mesaj.AdSoyad}\n" +
                            $"Müşterinin Mesajı: {mesaj.MesajDetay}";

            using var client = new HttpClient();
            client.BaseAddress = new Uri("https://api.openai.com/");
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var requestBody = new
            {
                model = "gpt-4o-mini",
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                },
                temperature = 0.6
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("v1/chat/completions", jsonContent);
            var responseString = await response.Content.ReadAsStringAsync();

            var json = JsonNode.Parse(responseString);

            string? textContent = json?["choices"]?[0]?["message"]?["content"]?.ToString();

            #endregion

            #region Email_Gonderme

            MimeMessage mimeMessage = new MimeMessage();
            MailboxAddress mailboxAddressFrom = new MailboxAddress("YapayZekaEntegrasyonu Admin", "projeicin10@gmail.com");
            mimeMessage.From.Add(mailboxAddressFrom);

            MailboxAddress mailboxAddressTo = new MailboxAddress(mesaj.AdSoyad, mesaj.Email);
            mimeMessage.To.Add(mailboxAddressTo);

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = textContent ?? "Mesajınız başarıyla alındı. En kısa sürede dönüş sağlanacaktır.";
            mimeMessage.Body = bodyBuilder.ToMessageBody();

            mimeMessage.Subject = "YapayZekaEntegrasyonu Destek Talebi Yanıtı";

            using var client2 = new SmtpClient();
            client2.Connect("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls);
            client2.Authenticate("", "");
            client2.Send(mimeMessage);
            client2.Disconnect(true);

            #endregion

            #region openAiDbKayıt

            SendOpenAi sendOpenAi = new SendOpenAi()
            {
                MessageDetail = textContent,
                AliciMail = mesaj.Email,        
                AliciAdSoyad = mesaj.AdSoyad,     
                SendDate = DateTime.Now
            };

            _context.SendOpenAis.Add(sendOpenAi);
            _context.SaveChanges();

            _context.SendOpenAis.Add(sendOpenAi);
            _context.SaveChanges();

            #endregion





            return RedirectToAction("Index");
        }

        public PartialViewResult SubscribeEmail()
        {
            return PartialView();
        }

        [HttpPost]
        public IActionResult SubscribeEmail(string email)
        {
            return View();
        }
    }
}

