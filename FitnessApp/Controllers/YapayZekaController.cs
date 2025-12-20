using FitnessApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitnessApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class YapayZekaController : ControllerBase
    {
        private readonly GeminiService _geminiService;

        public YapayZekaController(GeminiService geminiService)
        {
            _geminiService = geminiService;
        }

        // 🔥 KRİTİK AYAR: Bu satır sayesinde giriş yapmadan da çalışır!
        [HttpPost("analiz-et")]
        [AllowAnonymous]
        public async Task<IActionResult> VucutAnaliziYap([FromForm] AnalizIstegi request)
        {
            // Basit kontrol
            if (string.IsNullOrEmpty(request.Soru))
            {
                return BadRequest(new { cevap = "Lütfen bir soru yazın." });
            }

            try
            {
                byte[]? resimBytes = null;

                if (request.Resim != null && request.Resim.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await request.Resim.CopyToAsync(memoryStream);
                        resimBytes = memoryStream.ToArray();
                    }
                }

                // Servise gönder
                var sonuc = await _geminiService.GetVucutAnalizi(request.Soru, resimBytes);

                // Başarılı cevap
                return Ok(new { Cevap = sonuc });
            }
            catch (Exception ex)
            {
                // Hata olursa 500 koduyla hatayı döndür
                return StatusCode(500, new { cevap = "Sunucu Hatası: " + ex.Message });
            }
        }
    }

    public class AnalizIstegi
    {
        public string Soru { get; set; }
        public IFormFile? Resim { get; set; }
    }
}