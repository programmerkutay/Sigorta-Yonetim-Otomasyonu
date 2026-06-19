using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace YapayZekaEntegrasyonu.Services
{
    public class AIService
    {
        private readonly string _apiKey = "";
        private readonly string _model = "gpt-4o-mini"; 

        public async Task<string> PredictCategoryAsync(string messageText)
        {
            var url = "https://api.openai.com/v1/chat/completions";

            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = "Sen bir sigorta şirketi yapay zeka asistanısın. Kullanıcı mesajlarını sigortacılık alanında kategorize edersin. Geriye sadece ve sadece şu listedeki tam kategori adını döndür: Kasko, Trafik Sigortası, Sağlık Sigortası, Konut Sigortası, Hasar Bildirimi, Fiyat Teklifi, Poliçe Yenileme, Genel Soru, İletişim Talebi. Başka hiçbir açıklama, nokta, tire veya ekstra kelime yazma!" },
                    new { role = "user", content = messageText }
                },
                temperature = 0.3 
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await http.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"OpenAI API Hatası (Kategori): {response.StatusCode} - {errContent}");
            }

            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);
            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content").GetString();

            return text?.Trim() ?? "Genel Soru";
        }

        public async Task<string> PredictPriorityAsync(string messageText)
        {
            var url = "https://api.openai.com/v1/chat/completions";

            using var http = new HttpClient();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);

            var requestBody = new
            {
                model = _model,
                messages = new[]
                {
                    new { role = "system", content = "Sen bir sigorta şirketi aciliyet analiz uzmanısın. Kullanıcı mesajının aciliyet seviyesini belirlersin. Geriye SADECE VE SADECE şu 3 seçenekten birini direkt kelime olarak döndür: High, Medium, Low. Başka hiçbir açıklama, cümle veya harf yazma!\n\nKurallar:\n- Kaza, çarpışma, araç hasarı, kasko ihbarı, su baskını, boru patlaması, yangın, sel, deprem hasarı, acil ameliyat, yaralanma → High\n- Fiyat teklifi isteme, poliçe yenileme, fiyat sorma, prim hesaplama, BES işlemleri → Medium\n- Genel bilgi alma, adres sorma, şube çalışma saatleri, merak edilen genel sorular → Low" },
                    new { role = "user", content = messageText }
                },
                temperature = 0.2
            };

            var json = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await http.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var errContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"OpenAI API Hatası (Öncelik): {response.StatusCode} - {errContent}");
            }

            var result = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(result);
            var text = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content").GetString();

            return text?.Trim() ?? "Low";
        }
    }
}