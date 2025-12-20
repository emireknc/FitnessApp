using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace FitnessApp.Services
{
    public class GeminiService
    {
        public async Task<string> GetVucutAnalizi(string prompt, byte[] imageBytes = null)
        {
            // Masaüstündeki apikey.txt dosyasını okuyoruz
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string keyPath = Path.Combine(desktopPath, "apikey.txt");
            string apiKey = "";

            try
            {
                if (File.Exists(keyPath)) apiKey = (await File.ReadAllTextAsync(keyPath)).Trim();
                else return "HATA: Masaüstünde 'apikey.txt' bulunamadı.";
            }
            catch { return "Dosya okuma hatası."; }

            using (var client = new HttpClient())
            {
                // 🔥 İŞTE SENİN MODELİN: Ekran görüntüsünde yazan 'gemini-3-flash-preview'
                // Google bu modeli senin hesabına tanımlamış, o yüzden bunu kullanıyoruz.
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