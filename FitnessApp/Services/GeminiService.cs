using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Microsoft.AspNetCore.Hosting; // Bu kütüphane yolu bulmamızı sağlar

namespace FitnessApp.Services
{
    public class GeminiService
    {
        private readonly IWebHostEnvironment _env;

        // Dependency Injection ile ortam bilgisini alıyoruz
        public GeminiService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string> GetVucutAnalizi(string prompt, byte[] imageBytes = null)
        {
            // 1. Projenin ANA kök dizinini bulur (Web uygulamaları için en doğrusu budur)
            string rootPath = _env.ContentRootPath;
            string keyPath = Path.Combine(rootPath, "apikey.txt");
            string apiKey = "";

            try
            {
                if (File.Exists(keyPath))
                {
                    apiKey = await File.ReadAllTextAsync(keyPath);
                    apiKey = apiKey.Trim();
                }
                else
                {
                    // Dosya bulunamazsa tam olarak nerede aradığını hatada gösterelim
                    return $"HATA: 'apikey.txt' dosyası bulunamadı! \nAranan Yer: {keyPath}";
                }
            }
            catch (Exception ex)
            {
                return "Dosya okuma hatası: " + ex.Message;
            }

            using (var client = new HttpClient())
            {
                // Model: gemini-3-flash-preview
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
                    var jsonResponse = JObject.Parse(resultJson);

                    if (jsonResponse["error"] != null)
                    {
                        return "Google Hatası: " + jsonResponse["error"]?["message"]?.ToString();
                    }

                    var textResponse = jsonResponse["candidates"]?[0]?["content"]?["parts"]?[0]?["text"]?.ToString();
                    return textResponse ?? "Cevap boş geldi.";
                }
                catch (Exception ex)
                {
                    return "Teknik Hata: " + ex.Message;
                }
            }
        }
    }
}