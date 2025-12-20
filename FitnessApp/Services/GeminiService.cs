using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.Extensions.Configuration; // Bu gerekli

namespace FitnessApp.Services
{
    public class GeminiService
    {
        private readonly IConfiguration _configuration;

        // Dependency Injection ile Configuration'ı alıyoruz (Secret'lara buradan erişeceğiz)
        public GeminiService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> GetVucutAnalizi(string prompt, byte[] imageBytes = null)
        {
            // 1. API Anahtarını User Secrets'tan (veya sunucudaysa Environment'tan) çeker
            string apiKey = _configuration["Gemini:ApiKey"];

            if (string.IsNullOrEmpty(apiKey))
            {
                return "HATA: API Anahtarı bulunamadı! Lütfen 'Manage User Secrets' ile 'Gemini:ApiKey' alanını ekleyin.";
            }

            using (var client = new HttpClient())
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3-flash-preview:generateContent?key={apiKey}";

                object requestBody;

                if (imageBytes != null && imageBytes.Length > 0)
                {
                    requestBody = new
                    {
                        contents = new[] {
                            new {
                                parts = new object[] {
                                    new { text = prompt },
                                    new { inline_data = new { mime_type = "image/jpeg", data = Convert.ToBase64String(imageBytes) } }
                                }
                            }
                        }
                    };
                }
                else
                {
                    requestBody = new
                    {
                        contents = new[] {
                            new {
                                parts = new[] { new { text = prompt } }
                            }
                        }
                    };
                }

                try
                {
                    var jsonRequest = JsonConvert.SerializeObject(requestBody);
                    var content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

                    var response = await client.PostAsync(url, content);
                    var resultJson = await response.Content.ReadAsStringAsync();

                    // Gelen JSON'u parse et
                    var jsonResponse = JObject.Parse(resultJson);

                    // Hata kontrolü
                    if (jsonResponse["error"] != null)
                    {
                        string mainError = jsonResponse["error"]?["message"]?.ToString();
                        return $"Google Hatası: {mainError}";
                    }

                    // Cevabı al
                    var textResponse = jsonResponse["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                    return textResponse ?? "Yapay zekadan boş cevap döndü.";
                }
                catch (Exception ex)
                {
                    return "Bağlantı Hatası: " + ex.Message;
                }
            }
        }
    }
}